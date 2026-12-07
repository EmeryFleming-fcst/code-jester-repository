using System;
using Chimera.Enums;
using Godot;

namespace Chimera.Modules.Movement;

/// <summary>
/// An interface that represents a type of movement an actor can perform.
/// </summary>
public interface IMovementContext
{
    public void SetupMovement(CharacterBody2D movingBody, float movementSpeed = 0.0f);
    public EMovementType GetMovementType();
    public void ToggleMovementEnabled(bool enabled);
    public void Move(Vector2 direction = new Vector2(), float delta = 0.0f);
    public void StopMovement();
    public void RegisterForMovementStarted(Action eventCallback);
    public void UnregisterMovementStarted(Action eventCallback);
    public void RegisterForMovementStopped(Action eventCallback);
    public void UnregisterMovementStopped(Action eventCallback);

} // end interface