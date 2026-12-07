using System;

namespace Chimera.Modules.Movement;

/// <summary>
/// An interface that represents a type of movement an actor can perform.
/// </summary>
public interface IMovementContext
{
    public void SetupMovement(float movementSpeed = 0.0f);
    public void ToggleMovementEnabled(bool enabled);
    public void Move(float delta = 0.0f);
    public void StopMovement();
    public void RegisterForMovementStarted(Action eventCallback);
    public void UnregisterMovementStarted(Action eventCallback);

} // end interface