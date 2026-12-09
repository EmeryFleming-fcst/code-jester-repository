using System;
using Chimera.Actors;
using Chimera.Enums;
using Godot;
namespace Chimera.Modules.Movement;

/// <summary>
/// An interface that represents a type of movement an actor can perform.
/// </summary>
public interface IMovementFragment
{
    public event EventHandler MovementStarted;
    public event EventHandler MovementStopped;
    
    public void SetupMovement(AMovingActor movingBody, float movementSpeed = 0.0f);
    public void SetMovementSpeed(float movementSpeed);
    public EMovementType GetMovementType();
    public void Move(Vector2 direction = new Vector2(), double delta = 0.0f);
    public void RegisterForMovementStarted(EventHandler eventCallback);
    public void UnregisterMovementStarted(EventHandler eventCallback);
    public void RegisterForMovementStopped(EventHandler eventCallback);
    public void UnregisterMovementStopped(EventHandler eventCallback);

} // end interface