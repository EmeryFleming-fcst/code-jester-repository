using System;
using Godot;
using Chimera.Modules.Pooling;
using Chimera.Statics;
namespace Chimera.Actors;

/// <summary>
/// An implementation of AMovingActor for the subwoofer class.
/// </summary>
public partial class ASubwoofer : FPoolableActorFragment
{
    #region EVENTS
    
    public override event EventHandler OnReadyToDestroy;
    public override event EventHandler OnReadyToDespawn; 
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private Sprite2D shadowSprite;
    [Export] private AnimationPlayer baseAnimationPlayer;
    [Export] private AnimationPlayer shadowAnimationPlayer;
    [Export] private VisibleOnScreenNotifier2D visibleOnScreenNotifier2D;

    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        visibleOnScreenNotifier2D.ScreenExited += HandleOnScreenExited;
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        baseAnimationPlayer.Stop();
        shadowAnimationPlayer.Stop();
        OnReadyToDespawn = null;
        OnReadyToDestroy = null;
        ownerObjectPool = null;
        visibleOnScreenNotifier2D.ScreenExited -= HandleOnScreenExited;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS
    
    /// <inheritdoc/>
    public override void Initialize(MObjectPoolModule<FPoolableActorFragment> owner, Vector2 moveDirection)
    {
        base.Initialize(owner, moveDirection);
        movementModule.Initialize(this, movementSpeed);

    } // end method

    /// <summary>
    /// Called to try to terminate the actor.
    /// </summary>
    public void TryKillActor()
    {
        OnReadyToDestroy?.Invoke(this, EventArgs.Empty);
        IsReadyForDeletion = true;
        ownerObjectPool.ReturnPoolableFragment(this);

    } // end method

    /// <summary>
    /// Moves the Subwoofer actor through physics processing.
    /// </summary>
    /// <param name="delta">The delta time value</param>
    public override void PhysicsProcess(double delta)
    {
        movementModule.Move(movementDirection, delta);
        
    } // end method
    
    #endregion
    
    #region PROTECTED METHODS

    /// <inheritdoc/>
    protected override void OnSpawned()
    {
        baseSprite.SetVisible(true);
        shadowSprite.SetVisible(true);
        visibleOnScreenNotifier2D.SetVisible(true);
        baseAnimationPlayer.Play(AnimationStatics.WALK);
        
        base.OnSpawned();
        
    } // end method

    /// <inheritdoc/>
    protected override void OnDespawned()
    {
        baseSprite.SetVisible(false);
        shadowSprite.SetVisible(false);
        visibleOnScreenNotifier2D.SetVisible(false);
        baseAnimationPlayer.Stop();
        
        base.OnDespawned();
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Handles the OnScreenExited event being fired from the
    /// VisibleOnScreenNotifier2D.
    /// </summary>
    private void HandleOnScreenExited()
    {
        OnReadyToDespawn?.Invoke(this, EventArgs.Empty);
        ownerObjectPool.ReturnPoolableFragment(this);

    } // end method
    
    #endregion
    
} // end class