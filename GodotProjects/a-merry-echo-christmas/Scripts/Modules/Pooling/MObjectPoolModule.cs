using System;
using System.Collections.Generic;
using Godot;
namespace Chimera.Modules.Pooling;

/// <summary>
/// A Generic class for object pooling
/// </summary>
/// <typeparam name="T">A generic that must be both a Node and an IPoolableFragment</typeparam>
public class MObjectPoolModule<T> : IDisposable where T : Node, IPoolableFragment
{
    #region PUBLIC EVENTS

    public event EventHandler OnObjectGet;
    public event EventHandler OnObjectReturned;
    public event EventHandler OnObjectRemoved;
    public event EventHandler OnPoolEmpty;
    public event EventHandler InitializationCompleted;
    
    #endregion
    
    #region PUBLIC VARIABLES

    public bool IsInitialized { get; private set; }

    #endregion
    
    #region PRIVATE VARIABLES
    
    private readonly PackedScene scene;
    private readonly Node rootNode;
    private readonly List<T> allPoolableFragments;
    private readonly List<T> pooledFragments;
    private readonly List<string> pendingScenePaths = new();
    private readonly bool poolCanExpand;
    private bool isInitializing;

    #endregion
    
    #region PUBLIC METHODS
    
    /// <summary>
    /// The constructor for the object pool that uses a single packed scene to generate the pool.
    /// </summary>
    /// <param name="scene">The packed scene to be spawned</param>
    /// <param name="rootNode">The root node the packed scene should be attached to</param>
    /// <param name="canExpand">True if the object pool can expand beyond its capacity</param>
    /// <param name="prewarm">True if the pool should be prewarmed</param>
    /// <param name="prewarmCount">The amount the pool should be prewarmed by</param>
    public MObjectPoolModule(PackedScene scene, Node rootNode, bool canExpand, 
        bool prewarm = false, int prewarmCount = 0)
    {
        // Set the passed values.
        this.scene = scene;
        this.rootNode = rootNode;
        poolCanExpand = canExpand;
        
        // Create the empty lists.
        pooledFragments = new();
        allPoolableFragments = new();
        
        if(prewarm)
        { 
            if(prewarmCount < 0) prewarmCount = 0;
            PrewarmPoolableFragments(prewarmCount);
        }
        
    } // end method

    /// <summary>
    /// The constructor for the object pool that use an array of packed scenes. The default behavior is to
    /// step through the array and instantiate each packed scene.
    /// </summary>
    /// <param name="scenes">The packed scenes to pool</param>
    /// <param name="rootNode">The root node where they are to be spawned</param>
    public MObjectPoolModule(string[] scenes, Node rootNode)
    {
        this.rootNode = rootNode;
        poolCanExpand = false;

        pooledFragments = new();
        allPoolableFragments = new();
        pendingScenePaths.AddRange(scenes);
        
        foreach (string scenePath in scenes)
        {
            Error error = ResourceLoader.LoadThreadedRequest(
                scenePath,
                "PackedScene"
            );

            if (error != Error.Ok)
            {
                GD.PushWarning($"Failed to request scene: {scenePath}");
            }
        }
        
        isInitializing = true;

    } // end method

    /// <summary>
    /// Returns a pooled fragment.
    /// </summary>
    /// <param name="index">The index of the fragment to be retrieved</param>
    /// <returns>A pooled fragment, or null if the object pool is empty</returns>
    public T GetPooledFragment(int index = 0)
    {
        if(index < 0 || index >= pooledFragments.Count) index = 0;
        return GetPooledFragmentByIndex(index);
        
    } // end method

    /// <summary>
    /// Returns a random pooled fragment from the object pool.
    /// </summary>
    /// <returns>A pooled fragment, or null if the object pool is empty</returns>
    public T GetRandomPooledFragment()
    {
        // If the pool is empty, revert to standard 
        if(pooledFragments.Count == 0) return GetPooledFragment();
        
        int index = GD.RandRange(0, pooledFragments.Count - 1);
        return GetPooledFragmentByIndex(index);
        
    } // end method

    /// <summary>
    /// Returns a poolable fragment to the pool.
    /// </summary>
    /// <param name="fragment">The fragment to return</param>
    /// <returns>True if the fragment was successfully returned, otherwise false</returns>
    public bool ReturnPoolableFragment(T fragment)
    {
        // Validate that it's a valid instance, it belongs to the pool, and that it isn't already pooled.
        if(fragment == null || !GodotObject.IsInstanceValid(fragment)) return false;
        if(!allPoolableFragments.Contains(fragment)) return false;
        if(fragment.IsPooled) return false;

        // Handle deletion of fragment.
        if (fragment.IsReadyForDeletion)
        {
            RemoveFragment(fragment);
            fragment.QueueFree();
            
            if (allPoolableFragments.Count == 0)
            {
                OnPoolEmpty?.Invoke(this, EventArgs.Empty);
            }
            
            return true;
        }
        
        // Return the fragment to the pool.
        fragment.DeactivateToPool();
        pooledFragments.Add(fragment);
        OnObjectReturned?.Invoke(this, EventArgs.Empty);
        
        return true;

    } // end method

    /// <summary>
    /// Returns the total number of poolable objects within the pool.
    /// </summary>
    /// <returns>An integer of the total number of poolable objects</returns>
    public int GetTotalPoolableFragmentCount()
    {
        return allPoolableFragments.Count;
        
    } // end method
    
    /// <summary>
    /// Returns the number of objects currently pooled.
    /// </summary>
    /// <returns>An integer of the number of objects current pooled</returns>
    public int GetPooledFragmentCount()
    {
        return pooledFragments.Count;

    } // end method

    /// <summary>
    /// Returns the number of objects currently active an unpooled.
    /// </summary>
    /// <returns>The number of objects active and unpooled</returns>
    public int GetActivePoolableFragmentCount()
    {
        return allPoolableFragments.Count - pooledFragments.Count;
        
    } // end method
    
    /// <summary>
    /// Disposes of the object pool.
    /// </summary>
    public void Dispose()
    {
        ClearPool();
        pendingScenePaths.Clear();
        OnObjectGet = null;
        OnObjectReturned = null;
        OnPoolEmpty = null;
        OnObjectRemoved = null;
        InitializationCompleted = null;

    } // end method
    
    /// <summary>
    /// Processes the initialization of the scenes.
    /// </summary>
    public void ProcessInitialization()
    {
        if (!isInitializing) return;

        for (int i = pendingScenePaths.Count - 1; i >= 0; i--)
        {
            string scenePath = pendingScenePaths[i];
            
            ResourceLoader.ThreadLoadStatus status = ResourceLoader.LoadThreadedGetStatus(scenePath);

            if (status == ResourceLoader.ThreadLoadStatus.Loaded)
            {
                PackedScene packedScene = ResourceLoader.LoadThreadedGet(scenePath) as PackedScene;

                if (packedScene != null)
                {
                    T fragment = InstantiateSceneToFragment(packedScene);
                    pooledFragments.Add(fragment);
                    allPoolableFragments.Add(fragment);
                }
                
                pendingScenePaths.RemoveAt(i);
                break;
            }

            if (status == ResourceLoader.ThreadLoadStatus.Failed ||
                status == ResourceLoader.ThreadLoadStatus.InvalidResource)
            {
                GD.PushWarning($"Failed to load scene: {scenePath}");
                pendingScenePaths.RemoveAt(i);
            }
        }

        if (pendingScenePaths.Count == 0)
        {
            isInitializing = false;
            IsInitialized = true;
            
            InitializationCompleted?.Invoke(this, EventArgs.Empty);
        }

    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Prewarms the pool with a specified number of objects. If the pool is not empty,
    /// exits without modifying the pool. If the prewarmCount is 0, exits without modifying the pool.
    /// </summary>
    /// <param name="prewarmCount">The number of objects to prewarm the pool with</param>
    private void PrewarmPoolableFragments(int prewarmCount)
    {
        if (pooledFragments.Count != 0 || prewarmCount == 0) return;
        
        for (int i = 0; i < prewarmCount; i++)
        {
            T fragment = InstantiateSceneToFragment(scene);
            pooledFragments.Add(fragment);
            allPoolableFragments.Add(fragment);
        }
        
    } // end method

    /// <summary>
    /// Returns a pooled fragment by the passed index.
    /// </summary>
    /// <param name="index">The index of the fragment to be retrieved</param>
    /// <returns>A reference to the pooled fragment. If the pool is empty and cannot expand, return false</returns>
    private T GetPooledFragmentByIndex(int index)
    {
        T instance = null;
        
        // This check is to ensure a valid instance is found, even if the fragment was freed externally.
        while (pooledFragments.Count > 0)
        {
            // Prepare for last-index swap to avoid list shifting.
            int lastIndex = pooledFragments.Count - 1;
            instance = pooledFragments[index];
            
            // Swap indices and remove the item.
            pooledFragments[index] =  pooledFragments[lastIndex];
            pooledFragments.RemoveAt(lastIndex);
            
            // If the fragment is valid, break out of the loop.
            if (IsFragmentValid(instance)) break;
            
            // If the fragment is invalid, remove it from the created list and prepare for next iteration.
            allPoolableFragments.Remove(instance);
            instance = null;
            index = 0;
        }
        
        if (instance == null)
        {
            if (!poolCanExpand)
            {
                return null;
            }
            
            instance = scene.Instantiate<T>();
            rootNode.AddChild(instance);
            allPoolableFragments.Add(instance);
        }
        
        instance.ActivateFromPool();
        OnObjectGet?.Invoke(this, EventArgs.Empty);

        if (allPoolableFragments.Count == 0)
        {
            OnPoolEmpty?.Invoke(this, EventArgs.Empty);
        }
        
        return instance;

    } // end method

    /// <summary>
    /// Instantiates the passed scene.
    /// </summary>
    /// <param name="sceneFragment">The scene to be instantiated</param>
    private T InstantiateSceneToFragment(PackedScene sceneFragment)
    {
        T instance = sceneFragment.Instantiate<T>();
        rootNode.AddChild(instance);
        instance.DeactivateToPool();

        return instance;

    } // end method

    /// <summary>
    /// Clears the pool of all poolable objects.
    /// </summary>
    private void ClearPool()
    {
        foreach (T fragment in allPoolableFragments)
        {
            if (GodotObject.IsInstanceValid(fragment))
            {
                fragment.QueueFree();
            }
        }
        
        pooledFragments.Clear();
        allPoolableFragments.Clear();
        
    } // end method

    /// <summary>
    /// Removes the fragment from the pool.
    /// </summary>
    /// <param name="fragment">The fragment to be removed</param>
    private void RemoveFragment(T fragment)
    {
        RemoveByReference(pooledFragments, fragment);
        RemoveByReference(allPoolableFragments, fragment);
        OnObjectRemoved?.Invoke(this, EventArgs.Empty);
        
    } // end method

    /// <summary>
    /// Removes the fragment from the list if it's found
    /// </summary>
    /// <param name="list">The list to remove the fragment from</param>
    /// <param name="fragment">The fragment to be removed</param>
    private void RemoveByReference(List<T> list, T fragment)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(list[i], fragment))
            {
                list.RemoveAt(i);
                return;
            }
        }
        
    } // end method

    /// <summary>
    /// Checks to see is the fragment is a valid instance.
    /// </summary>
    /// <param name="fragment">The fragment to be checked</param>
    /// <returns>True if the instance is valid and the fragment is not queued for deletion</returns>
    private bool IsFragmentValid(T fragment)
    {
        return (GodotObject.IsInstanceValid(fragment) && !fragment.IsQueuedForDeletion());
        
    } // end method
    
    #endregion
    
} // end class