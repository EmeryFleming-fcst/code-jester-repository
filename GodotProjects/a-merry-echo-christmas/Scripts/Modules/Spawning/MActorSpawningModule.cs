using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Chimera.Enums;
using Chimera.Modules.Pooling;
using Chimera.Modules.Processing;
namespace Chimera.Modules.Spawning;

/// <summary>
/// A Module for creating spawning fragments.
/// </summary>
/// <remarks>If spawnRandom is disabled, the maxDelay will be used as the delay time</remarks>
/// <remarks><b>Initialize must be called before this object can be used</b></remarks>
public partial class MActorSpawningModule : Marker2D, IProcessingFragment
{
    #region EVENTS

    public event EventHandler FragmentReadyToSpawn;
    public event EventHandler SpawningCompleted;
    
    #endregion
    
    #region EXPORT VARIABLES

    [ExportGroup("Scenes")] 
    [Export] private string[] scenes;
    
    [ExportGroup("Settings")] 
    [Export] public bool IsOneShot { get; set; }
    [Export] public bool DestroyOnComplete { get; set; }
    [Export] public bool ObjectsPooled { get; set; }
    [Export] public bool IsRandomDelay { get; set; }
    [Export] public bool DelayOnSpawn { get; set; }
    [Export] public double MinDelay { get; set; }
    [Export] public double MaxDelay { get; set; }
    [Export] public Vector2 SpawnPosition { get; set; }
    [Export] public Vector2 SpawnFacingDirection { get; set; }
    

    #endregion
    
    #region PRIVATE VARIABLES

    private Node parentNode;
    private MObjectPoolModule<FPoolableActorFragment> objectPool;
    private List<string> sceneFragments;
    private double timeElapsed;
    private double currentDelay;
    private bool isActorReadyToSpawn;
    private bool collectionDepleted;

    #endregion

    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        // Clear Events
        FragmentReadyToSpawn = null;
        SpawningCompleted = null;
        
        // Handle the object pool
        if (objectPool != null)
        {
            objectPool.OnPoolEmpty -= HandleOnPoolEmpty;
            objectPool.Dispose();
            objectPool = null;
        }
        
        // Clear the list
        sceneFragments = null;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region INTERFACE METHODS
    
    /// <summary>
    /// Not implemented
    /// </summary>
    /// <param name="delta">The delta variable</param>
    public void Process(double delta) {} // end method

    /// <inheritdoc/>
    public void PhysicsProcess(double delta)
    {
        if (!objectPool.IsInitialized)
        {
            objectPool.ProcessInitialization();
            return;
        }
        
        // Lock process for processing.
        if (isActorReadyToSpawn) return;
        
        // Update time
        timeElapsed += delta;
        
        // Stop execution until time overlaps currentDelay
        if (timeElapsed < currentDelay) return;
        
        // Invoke the event as long as spawning is not completed.
        if (!CheckSpawnCompletionCondition())
        {
            isActorReadyToSpawn = true;
            FragmentReadyToSpawn?.Invoke(this, EventArgs.Empty);
            timeElapsed = 0.0;
            currentDelay = CalculateDelay();
            
        }
        else
        {
            OnSpawnComplete();
        }
        
    } // end method

    /// <inheritdoc/>
    public EProcessingFragmentType GetProcessingFragmentType()
    {
        return EProcessingFragmentType.Physics;
        
    } // end method
    
    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Initializes the module with default values set through the inspector.
    /// </summary>
    public void Initialize()
    {
        parentNode = this;

        if (DelayOnSpawn)
        {
            currentDelay = CalculateDelay();
            isActorReadyToSpawn = false;
        }
        else
        {
            currentDelay = 0.0f;
            isActorReadyToSpawn = true;
            FragmentReadyToSpawn?.Invoke(this, EventArgs.Empty);
        }

        if (ObjectsPooled)
        {
            objectPool = new MObjectPoolModule<FPoolableActorFragment>(scenes, parentNode);
            objectPool.OnPoolEmpty += HandleOnPoolEmpty;
            objectPool.OnObjectReturned += HandleOnObjectReturned;
        }
        else
        {
            sceneFragments = scenes.ToList();
        }

    } // end method

    /// <summary>
    /// Initializes the Actor Spawning Module and overrides the inspector set values.
    /// </summary>
    /// <param name="spawnParams">A structure containing parameter options</param>
    /// <param name="minDelay">The minimum delay in-between spawns</param>
    /// <param name="maxDelay">The maximum delay in-between spawns. Used if RandomDelay is set to false</param>
    /// <param name="spawnFragments">A collection of scenes to spawn</param>
    /// <param name="spawnPoint">The location the fragment should spawn. Defaults to this node</param>
    /// <param name="spawnNode">The node the fragment is added as a child to. Default to this node</param>
    /// <param name="spawnDirection">The direction the spawned object should be facing</param>
    public void Initialize(PSpawningModuleParams spawnParams, float minDelay = 0.0f, float maxDelay = 0.0f,
        string[] spawnFragments = null, Vector2 spawnDirection = default, Vector2 spawnPoint = default, 
        Node spawnNode = null)
    {
        // Use SpawningModuleParams to get setting values.
        IsOneShot = spawnParams.IsOneShot;
        IsRandomDelay = spawnParams.DestroyOnComplete;
        ObjectsPooled = spawnParams.ObjectsPooled;
        IsRandomDelay = spawnParams.IsRandomDelay;
        DelayOnSpawn =  spawnParams.DelayOnSpawn;
        
        // Set Delays
        MinDelay = minDelay;
        MaxDelay = maxDelay;
        
        SpawnPosition = (spawnPoint == default) ? GlobalPosition : spawnPoint;
        SpawnFacingDirection = (spawnDirection == default) ? Vector2.Zero : spawnDirection;
        parentNode = spawnNode ?? this;

        // If overriden, replace PackedScene array
        if (spawnFragments != null)
        {
            scenes = null;
            scenes = spawnFragments;
        }

        if (DelayOnSpawn)
        {
            // Calculate the current delay to be used
            currentDelay = CalculateDelay();
            isActorReadyToSpawn = false;
        }
        else
        {
            currentDelay = 0.0f;
            isActorReadyToSpawn = true;
            FragmentReadyToSpawn?.Invoke(this, EventArgs.Empty);
        }

        if (ObjectsPooled)
        {
            objectPool = new MObjectPoolModule<FPoolableActorFragment>(scenes, parentNode);
            objectPool.OnPoolEmpty += HandleOnPoolEmpty;
            objectPool.OnObjectReturned += HandleOnObjectReturned;
        }
        else
        {
            sceneFragments = scenes.ToList();
        }

    } // end method

    /// <summary>
    /// Attempts to spawn an actor fragment.
    /// </summary>
    /// <param name="getRandomActor">True if the fragment should be random</param>
    /// <returns>The Actor Spawning Fragment. Null if it was invalid or if an actor can not be spawned</returns>
    public FActorSpawningFragment TrySpawnActorFragment(bool getRandomActor = false)
    {
        if (!isActorReadyToSpawn) return null;
        return getRandomActor ? SpawnRandomFragment() : SpawnFragment();
        
    } // end method

    /// <summary>
    /// Attempts to retrieve an actor fragment.
    /// </summary>
    /// <param name="getRandomActor">True if the fragment should be random</param>
    /// <returns>The Actor Poolable Fragment. Null if it was invalid or if an actor can not be spawned</returns>
    public FPoolableActorFragment TryGetActorFragment(bool getRandomActor = false)
    {
        if (!isActorReadyToSpawn) return null;
        return getRandomActor ? GetRandomFragment() : GetFragment();
        
    } // end method

    /// <summary>
    /// Forces the spawn to be completed.
    /// </summary>
    public void ForceSpawnComplete()
    {
        collectionDepleted = true;

    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Spawns a fragment based on the provided index.
    /// </summary>
    /// <param name="index">The index of the fragment to spawn</param>
    /// <returns>The spawning fragment. Null if objects are pooled or the fragment was invalid</returns>
    private FActorSpawningFragment SpawnFragment(int index = 0)
    {
        return SpawnFragmentFromSource(index);
        
    } // end method

    /// <summary>
    /// Spawns a fragment based on a randomly generated index.
    /// </summary>
    /// <returns>The spawning fragment. Null if objects are pooled or the fragment was invalid</returns>
    private FActorSpawningFragment SpawnRandomFragment()
    {
        return SpawnFragmentFromSource(Random.Shared.Next(0, sceneFragments.Count));
        
    } // end method

    /// <summary>
    /// Retrieves a fragment based on the provided index.
    /// </summary>
    /// <param name="index">The index of the fragment to retrieve</param>
    /// <returns>The poolable fragment. Null if objets are not pooled or the fragment was invalid</returns>
    private FPoolableActorFragment GetFragment(int index = 0)
    {
        return GetFragmentFromSource(index);
        
    } // end method

    /// <summary>
    /// Retrieves a fragment based on a randomly generated index.
    /// </summary>
    /// <returns>The pooled fragment. Null if objects are not pooled or the fragment was invalid</returns>
    private FPoolableActorFragment GetRandomFragment()
    {
        return GetFragmentFromSource(Random.Shared.Next(0, objectPool.GetPooledFragmentCount()));
        
    } // end method
    
    /// <summary>
    /// Spawns a fragment based on the passed index
    /// </summary>
    /// <param name="index">The index of the fragment spawn</param>
    /// <returns>The spawning fragment. Null if objects are pooled or the fragment was invalid</returns>
    private FActorSpawningFragment SpawnFragmentFromSource(int index)
    {
        if (ObjectsPooled) return null;
        
        if(sceneFragments == null || sceneFragments.Count == 0) return null;

        FActorSpawningFragment fragment = GD.Load<FActorSpawningFragment>(sceneFragments[index]);

        if (fragment != null)
        {
            fragment.OnFragmentSpawn();
            parentNode.AddChild(fragment);
            currentDelay = CalculateDelay();
            isActorReadyToSpawn = false;
        }

        if (IsOneShot)
        {
            sceneFragments.RemoveAt(index);
        }
        
        return fragment;
        
    } // end method

    /// <summary>
    /// Returns an Actor fragment from the pool.
    /// </summary>
    /// <param name="index">The index of the pooled fragment</param>
    /// <returns>The pooled Actor fragment. Null if object pooling is disabled or if the pooled actor was invalid</returns>
    private FPoolableActorFragment GetFragmentFromSource(int index)
    {
        if(!ObjectsPooled) return null;
        if (objectPool == null) return null;

        // Try to get the fragment.
        FPoolableActorFragment fragment = objectPool.GetPooledFragment(index);

        if (fragment != null)
        {
            fragment.Initialize(objectPool, SpawnFacingDirection);
            fragment.GlobalPosition = SpawnPosition;

            if (IsOneShot)
            {
                fragment.IsReadyForDeletion = true;
            }

            isActorReadyToSpawn = false;
            currentDelay = CalculateDelay();
        }
        else
        {
            if (CheckSpawnCompletionCondition())
            {
                OnSpawnComplete();
            }
        }
        
        return fragment;

    } // end method
    
    /// <summary>
    /// Calculates a delay and returns the value. If spawn random is set to false,
    /// returns the initialized max delay. If the min delay is greater than the max delay,
    /// returns the min delay.
    /// </summary>
    /// <returns>The calculated delay</returns>
    private double CalculateDelay()
    {
        if(!IsRandomDelay) return MaxDelay;
        if(MinDelay > MaxDelay) return MinDelay;
        
        return Random.Shared.NextSingle() * (MaxDelay - MinDelay) + MinDelay;

    } // end method

    /// <summary>
    /// Handles the OnPoolEmpty event from the Object Pool Module.
    /// </summary>
    /// <param name="sender">The object firing the event</param>
    /// <param name="eventArgs">The argument passed through the event</param>
    private void HandleOnPoolEmpty(object sender, EventArgs eventArgs)
    {
        collectionDepleted = true;
        OnSpawnComplete();

    } // end method

    /// <summary>
    /// Handles the OnObjectReturned event from the Object Pool module.
    /// </summary>
    /// <param name="sender">The object sending the event</param>
    /// <param name="eventArgs">The argument passed through the event</param>
    private void HandleOnObjectReturned(object sender, EventArgs eventArgs)
    {
        if (!isActorReadyToSpawn) return;
        FragmentReadyToSpawn?.Invoke(this, EventArgs.Empty);
        
    } // end method
    
    /// <summary>
    /// Checks to see if the conditions have been met to end spawning.
    /// </summary>
    /// <returns>True if the conditions have been met, otherwise false</returns>
    private bool CheckSpawnCompletionCondition()
    {
        if (collectionDepleted) return true;
        
        if (ObjectsPooled)
        {
            return objectPool.GetTotalPoolableFragmentCount() == 0;
        }
            
        return sceneFragments.Count == 0;

    } // end method

    /// <summary>
    /// Deals with class cleanup for if spawning is completed.
    /// </summary>
    private void OnSpawnComplete()
    {
        SpawningCompleted?.Invoke(this, EventArgs.Empty);
        
        if (DestroyOnComplete)
        {
            QueueFree();
        }
        else
        {
            SetProcess(false);
        }
        
    } // end method
    
    #endregion
    
} // end class
