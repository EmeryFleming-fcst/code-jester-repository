using Chimera.Actors;
namespace Chimera.Modules.Pooling;

/// <summary>
/// <para>An abstract class representing a poolable actor.</para>
/// <para>Implements the IPoolableFragment interface.</para>
/// <para>Adds OnSpawned and OnDespawned methods, as well as a protected collision shape.</para>
/// <para>The poolable actor shares the process type with its parent node.</para>
/// </summary>
public abstract partial class FPoolableActorFragment: AActor, IPoolableFragment
{
    #region PROPERTIES
    
    public bool IsPooled { get; private set; }
    public bool IsReadyForDeletion { get; set; }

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