using System;
using Chimera.Enums;
using Godot;
using Chimera.Modules.Movement;
using Chimera.Modules.Pooling;
using Chimera.Modules.Processing;
namespace Chimera.Actors;

/// <summary>
/// An implementation of AActor that moves, requiring a movement module and sprite visual.
/// </summary>
public abstract partial class AMovingActor : AActor, IProcessingFragment
{
    #region EVENTS

    public virtual event EventHandler OnReadyToDespawn;
    public virtual event EventHandler OnReadyToDestroy;
    
    #endregion
    
    #region EXPORT VARIABLES
    
    [ExportCategory("Component References")] 
    [Export] protected Sprite2D baseSprite;
    [Export] protected MMovementModule movementModule;
    
    [ExportCategory("Processor Settings")]
    [Export] protected EProcessingFragmentType processingFragmentType;
    
    [ExportCategory("Movement Settings")]
    [Export] protected Vector2 movementDirection;
    [Export] protected float movementSpeed;
    
    #endregion 
    
    #region PROTECTED VARIABLES
    
    protected bool lastFacingLeft;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        OnReadyToDestroy = null;
        OnReadyToDespawn = null;

        base._ExitTree();
        
    } // end method
    
    #endregion
    
    #region INTERFACE METHODS
    
    /// <inheritdoc/>
    public virtual void Process(double delta) {}

    /// <inheritdoc/>
    public virtual void PhysicsProcess(double delta) {}

    /// <inheritdoc/>
    public EProcessingFragmentType GetProcessingFragmentType()
    {
        return processingFragmentType;
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Initializes the actor.
    /// </summary>
    /// <param name="moveDirection">The direction the actor should move in</param>
    public virtual void Initialize(Vector2 moveDirection)
    {
        movementDirection = moveDirection;
        movementModule.Initialize(this, movementSpeed);
        
    } // end method
    
    /// <summary>
    /// Handles sprite flipping horizontally based on the movement direction.
    /// </summary>
    public void HandleSpriteFlipH()
    {
        // It no movement is occuring, face the last moving direction. Prevents sprite flickering.
        if (movementDirection.X == 0)
        {
            baseSprite.FlipH = lastFacingLeft;
        }
        else
        {
            baseSprite.FlipH = (movementDirection.X < 0);
            lastFacingLeft = (movementDirection.X < 0);
        }

    } // end method

    /// <summary>
    /// Handles sprite flipping horizontally based on the passed value.
    /// </summary>
    /// <param name="flipLeft">True if the sprite should flip left, otherwise false</param>
    public void HandleSpriteFlipH(bool flipLeft)
    {
        baseSprite.FlipH = flipLeft;
        lastFacingLeft = (movementDirection.X < 0);
        
    } // end method

    /// <summary>
    /// Toggles the movement of the moving actor.
    /// </summary>
    /// <param name="movementEnabled">True if the actor can move, otherwise false</param>
    public void ToggleMovement(bool movementEnabled)
    {
        movementModule.ToggleMovementEnabled(movementEnabled);
        
    } // end method

    /// <summary>
    /// Sets the movement direction of the moving actor.
    /// </summary>
    /// <param name="moveDirection">The direction the actor should move in</param>
    public void SetMovementDirection(Vector2 moveDirection)
    {
        movementDirection = moveDirection;
        
    } // end method

    /// <summary>
    /// Sets the movement speed of the moving actor.
    /// </summary>
    /// <param name="moveSpeed">The new movement speed of the actor</param>
    public void SetMovementSpeed(float moveSpeed)
    {
        movementModule.SetMovementSpeedOfAllFragments(moveSpeed);
        
    } // end method
    
    #endregion
    
} // end class