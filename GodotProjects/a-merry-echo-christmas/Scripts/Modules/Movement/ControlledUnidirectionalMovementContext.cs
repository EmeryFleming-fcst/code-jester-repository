using Godot;
using System;
using Chimera.Enums;
using Chimera.Modules.Movement;

/// <summary>
/// The movement context for user controlled movement in a single direction.
/// </summary>
public partial class ControlledUnidirectionalMovementContext : Node, IMovementContext
{
    #region Events

    private Action MovementStarted;
    private Action MovementEnded;
    
    #endregion
    
    #region Export Variables

    [Export] private bool canMoveOnStart;
    [Export] private EMovementType movementType;
    
    #endregion
    
    #region Private Variables

    private CharacterBody2D movingBody;
    private Vector2 movementVector;
    private float movementSpeed;
    private bool canMove;
    
    #endregion
    
    #region Godot Methods

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        canMove = canMoveOnStart;
        
    } // end method

    #endregion
    
    #region Interface Methods
    
    public void SetupMovement(CharacterBody2D movingBody, float movementSpeed = 0)
    {
        this.movingBody = movingBody;
        this.movementSpeed = movementSpeed;
        
    } // end method

    /// <summary>
    /// Returns the type of movement the context uses.
    /// </summary>
    /// <returns>The EMovementType the context is designed around</returns>
    public EMovementType GetMovementType()
    {
        return movementType;
    } // end method

    
    public void ToggleMovementEnabled(bool enabled)
    {
        canMove = enabled;
        
    } // end method

    public void Move(Vector2 direction, float delta = 0)
    {
        if (!canMove) return;
        
        movementVector = direction * movementSpeed * delta;
        KinematicCollision2D collisionInfo = movingBody.MoveAndCollide(movementVector);

        if (collisionInfo == null) return;
        
        movementVector = movementVector.Bounce(collisionInfo.GetNormal());

    } // end method

    public void StopMovement()
    {
        throw new NotImplementedException();
    }

    public void RegisterForMovementStarted(Action eventCallback)
    {
        throw new NotImplementedException();
    }

    public void UnregisterMovementStarted(Action eventCallback)
    {
        throw new NotImplementedException();
    }

    public void RegisterForMovementStopped(Action eventCallback)
    {
        throw new NotImplementedException();
    }

    public void UnregisterMovementStopped(Action eventCallback)
    {
        throw new NotImplementedException();
    }
    
    #endregion
    
} // end class