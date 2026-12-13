using System;
using Godot;
using Chimera.Actors;
using Chimera.Enums;
namespace Chimera.Modules.Movement;

/// <summary>
/// An interface representing a fragment that can be moved by a movement module.
/// </summary>
public interface IMovementFragment
{
    #region EVENTS
    
    public event EventHandler OnMovementStarted;
    public event EventHandler OnMovementStopped;
    
    #endregion
    
    #region PUBLIC METHODS
    
    /// <summary>
    /// Initializes the fragment with necessary values.
    /// </summary>
    /// <param name="movingBody">The actor that is moved by the fragment</param>
    /// <param name="moveSpeed">The movement speed the actor should be moved by</param>
    public void Initialize(AMovingActor movingBody, float moveSpeed = 0.0f);
    
    /// <summary>
    /// Moves an actor in a specific direction.
    /// </summary>
    /// <param name="direction">The direction the actor should be moved</param>
    /// <param name="delta">The delta time value</param>
    public void Move(Vector2 direction = new Vector2(), double delta = 0.0f);
    
    /// <summary>
    /// Sets the movement speed of the fragment.
    /// </summary>
    /// <param name="moveSpeed">The movement speed the actor should be moved by</param>
    public void SetMovementSpeed(float moveSpeed);
    
    /// <summary>
    /// Returns the movement type of this fragment.
    /// </summary>
    /// <returns>An enum of the movement type of the fragment</returns>
    public EMovementType GetMovementType();
    
    /// <summary>
    /// Registers a callback to the OnMovementStarted event.
    /// </summary>
    /// <param name="eventCallback">The callback to be registered to the event</param>
    public void RegisterForOnMovementStarted(EventHandler eventCallback);
    
    /// <summary>
    /// Unregisters a callback from the OnMovementStarted event.
    /// </summary>
    /// <param name="eventCallback">The callback to be unregistered from the event</param>
    public void UnregisterFromOnMovementStarted(EventHandler eventCallback);
    
    /// <summary>
    /// Registers a callback to the OnMovementStopped event.
    /// </summary>
    /// <param name="eventCallback">The callback to be registered to the event</param>
    public void RegisterForOnMovementStopped(EventHandler eventCallback);
    
    /// <summary>
    /// Unregisters a callback from the OnMovementStopped event.
    /// </summary>
    /// <param name="eventCallback">The callback to be unregistered from the event</param>
    public void UnregisterFromOnMovementStopped(EventHandler eventCallback);
    
    #endregion

} // end interface