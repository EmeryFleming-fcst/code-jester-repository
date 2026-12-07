using Godot;
namespace Chimera.Modules.Pooling;

/// <summary>
/// An abstract class representing a poolable character body.
/// Implements the IPoolableFragment interface.
/// Adds OnSpawned and OnDespawned methods, as well as a protected collision shape.
/// The poolable character body shares the process type with its parent node.
/// </summary>
public abstract partial class FPoolableCharacterBodyFragment: CharacterBody2D, IPoolableFragment
{
    #region Properties
    
    public bool IsPooled { get; private set; }
    public bool IsReadyForDeletion { get; set; }

    #endregion
    
    #region Protected Properties

    protected CollisionShape2D collider;
    
    #endregion
    
    #region Interface Methods
    
    /// <summary>
    /// Called when the fragment is retrieved from the pool.
    /// </summary>
    public void ActivateFromPool()
    {
        IsPooled = false;
        Visible = true;

        ProcessMode = ProcessModeEnum.Inherit;
        
        OnSpawned();

    } // end method

    /// <summary>
    /// Called when the fragment is returned to the pool.
    /// </summary>
    public void DeactivateToPool()
    {
        IsPooled = true;
        Visible = false;

        ProcessMode = ProcessModeEnum.Disabled;

        OnDespawned();
        
    } // end method
    
    #endregion
    
    #region Protected Methods
    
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