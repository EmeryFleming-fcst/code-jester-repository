using System;
using Chimera.Actors;
using Chimera.Enums;
using Godot;
namespace Chimera.Modules.Movement;

/// <summary>
/// A movement fragment for an entity that linearly moves in a specified direction.
/// </summary>
public partial class FLinearDirectionalMovementFragment : Node, IMovementFragment
{
    #region EVENTS
    
    public event EventHandler MovementStarted;
    public event EventHandler MovementStopped;
    
    #endregion
    
    #region EXPORT VARIABLES
    
    [Export] private EMovementType movementType;
    
    #endregion
    
    #region PRIVATE VARIABLES

    private AMovingActor characterBody;
    private float movementSpeed;
    
    #endregion
    
    #region GODOT METHODS

    /// <summary>
    /// Called when the object exits the tree.
    /// </summary>
    public override void _ExitTree()
    {
        MovementStarted = null;
        MovementStopped = null;
        
    } // end method

    #endregion
    
    #region INTERFACE METHODS
    
    /// <summary>
    /// Sets up the initial movement values for the fragment.
    /// </summary>
    /// <param name="movingBody">The CharacterBody2D being moved</param>
    /// <param name="movementSpeed">The movement speed of the CharacterBody2D</param>
    public void SetupMovement(AMovingActor movingBody, float movementSpeed = 0)
    {
        characterBody = movingBody;
        this.movementSpeed = movementSpeed;
        
    } // end method

    /// <summary>
    /// Sets the movement speed of the movement fragment.
    /// </summary>
    /// <param name="movementSpeed">The new movement speed for the movement fragment</param>
    public void SetMovementSpeed(float movementSpeed)
    {
        this.movementSpeed = movementSpeed;
        
    } // end method
    
    /// <summary>
    /// Returns the movement type of the fragment.
    /// </summary>
    /// <returns>An EMovementType representing the fragment's movement type</returns>
    public EMovementType GetMovementType()
    {
        return movementType;
        
    } // end method

    /// <summary>
    /// Moves the characterBody in the specified direction.
    /// </summary>
    /// <param name="direction">The direction the characterBody should move</param>
    /// <param name="delta">The delta time value</param>
    public void Move(Vector2 direction = new Vector2(), double delta = 0)
    {
        characterBody.Velocity = direction * movementSpeed;
        characterBody.HandleSpriteFlipH();
        characterBody.MoveAndSlide();

    } // end methods

    /// <summary>
    /// Stops the movement fragment from running.
    /// </summary>
    public void StopMovement()
    {
        MovementStopped?.Invoke(this, EventArgs.Empty);
        
    } // end method

    /// <summary>
    /// Registers the callback to the MovementStarted event.
    /// </summary>
    /// <param name="eventCallback">The callback being registered</param>
    public void RegisterForMovementStarted(EventHandler eventCallback)
    {
        MovementStarted += eventCallback;
        
    } // end method

    /// <summary>
    /// Unregisters the callback from the MovementStarted event.
    /// </summary>
    /// <param name="eventCallback">The callback being unregistered</param>
    public void UnregisterMovementStarted(EventHandler eventCallback)
    {
        MovementStarted -= eventCallback;
        
    } // end method

    /// <summary>
    /// Registers the callback to the MovementStopped event.
    /// </summary>
    /// <param name="eventCallback">The callback being registered</param>
    public void RegisterForMovementStopped(EventHandler eventCallback)
    {
        MovementStopped += eventCallback;
        
    } // end method

    /// <summary>
    /// Unregisters the callback from the MovementStopped event.
    /// </summary>
    /// <param name="eventCallback">The callback being unregistered</param>
    public void UnregisterMovementStopped(EventHandler eventCallback)
    {
        MovementStopped -= eventCallback;
        
    } // end method
    
    #endregion
    
} // end class