using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Chimera.Enums;

namespace Chimera.Modules.Movement;

/// <summary>
/// A module for handling various methods of movement and allowing swapping between them.
/// </summary>
public partial class CMovementModule : Node
{
    private readonly Dictionary<EMovementType, IMovementContext> movementContexts = new();
    private IMovementContext activeMovementContext;
    private bool canMove = true;
    
    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        // Get all the child movement contexts.
        foreach (Node child in GetChildren())
        {
            if (child is IMovementContext movementContext)
            {
                movementContexts.Add(movementContext.GetMovementType(), movementContext);
            }
        }
        
        // Set the starting movement context.
        if (movementContexts.Count <= 0) return;
        activeMovementContext = movementContexts.Values.First();

    } // end method

    public void ProcessMovement(Vector2 direction, float delta = 0.0f)
    {
        
    } // end method

    public void ProcessPhysicsMovement(Vector2 direction, float delta = 0.0f)
    {
        
    } // end method

    /// <summary>
    /// Sets the currently active movement context. If the MovementModule does not hold the MovementContext,
    /// returns false.
    /// </summary>
    /// <param name="movementType">The type of movement to be set</param>
    /// <returns>True if the movement context was properly set, otherwise false</returns>
    public bool TrySetMovementContext(EMovementType movementType)
    {
        if (movementContexts.TryGetValue(movementType, out activeMovementContext))
        {
            return true;
        }
        return false;
        
    } // end method
    
} // end class