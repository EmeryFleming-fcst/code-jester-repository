using Chimera.Actors;
using Godot;

namespace Chimera.Modules.Pooling;

/// <summary>
/// <para>An abstract class representing a poolable actor.</para>
/// <para>Implements the IPoolableFragment interface.</para>
/// <para>Adds OnSpawned and OnDespawned methods, as well as a protected collision shape.</para>
/// <para>The poolable actor shares the process type with its parent node.</para>
/// </summary>
///<remarks>Ensure Initialize is called before running this fragment</remarks>
public abstract partial class FPoolableActorFragment: AMovingActor, IPoolableFragment
{
    #region PROPERTIES
    
    public bool IsPooled { get; private set; }
    public bool IsReadyForDeletion { get; set; }

    #endregion
    
    #region PROTECTED VARIABLES
    
    protected MObjectPoolModule<FPoolableActorFragment> ownerObjectPool;
    
    #endregion
    
    #region INTERFACE METHODS
    
    /// <inheritdoc/>
    public void ActivateFromPool()
    {
        IsPooled = false;

        ProcessMode = ProcessModeEnum.Inherit;
        
        OnSpawned();

    } // end method

    /// <inheritdoc/>
    public void DeactivateToPool()
    {
        IsPooled = true;

        ProcessMode = ProcessModeEnum.Disabled;

        OnDespawned();
        
    } // end method
    
    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Initializes the fragment with the provided values.
    /// </summary>
    /// <param name="owner">The object pool that owns this fragment</param>
    /// <param name="moveDirection">The direction this fragment should move in</param>
    public virtual void Initialize(MObjectPoolModule<FPoolableActorFragment> owner, Vector2 moveDirection)
    {
        base.Initialize(moveDirection);
        ownerObjectPool = owner;
        
    } // end method
    
    #endregion
    
    #region PROTECTED METHODS
    
    /// <summary>
    /// Called when the object is spawned.
    /// </summary>
    protected virtual void OnSpawned() {}

    /// <summary>
    /// Called when the object is despawned.
    /// </summary>
    protected virtual void OnDespawned() {}
    
    #endregion
    
} // end class