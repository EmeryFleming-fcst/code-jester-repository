using System;
using Godot;
using System.Collections.Generic;
using System.Linq;
using Chimera.Actors;
using Chimera.Enums;
namespace Chimera.Modules.Movement;

/// <summary>
/// A module for handling various methods of movement and allowing swapping between them.
/// The SetupMovementFragments function must be called before movement can be processed.
/// </summary>
public partial class MMovementModule : Node
{
    #region EVENTS
    
    public event EventHandler OnMovementStarted;
    public event EventHandler OnMovementEnded;
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private bool canMoveOnStart;
    
    #endregion
    
    #region PRIVATE VARIABLES
    
    private readonly Dictionary<EMovementType, IMovementFragment> movementFragments = new();
    private AMovingActor movingActor;
    private IMovementFragment activeMovementFragment;
    private bool canMove;
    
    #endregion
    
    #region GODOT METHODS
    
    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        // Get all the child movement fragment.
        foreach (Node child in GetChildren())
        {
            if (child is IMovementFragment movementContext)
            {
                movementFragments.Add(movementContext.GetMovementType(), movementContext);
            }
        }
        
        // Set the starting movement context.
        if (movementFragments.Count == 0) return;
        TrySetMovementContext(movementFragments.Keys.First());

    } // end method

    /// <summary>
    /// Called when the module exits the tree.
    /// </summary>
    public override void _ExitTree()
    {
        if (activeMovementFragment != null)
        {
            activeMovementFragment.UnregisterMovementStarted(HandleOnMovementStarted);
            activeMovementFragment.UnregisterMovementStopped(HandleOnMovementStopped);
        }
        
        OnMovementStarted = null;
        OnMovementEnded = null;
        
    } // end method
    
    #endregion

    #region PUBLIC METHODS

    /// <summary>
    /// Sets up the fragments with the character body they will be moving, along with a movement speed.
    /// </summary>
    /// <param name="movingActor">The actor being moved</param>
    /// <param name="movementSpeed">The movement speed of the character body</param>
    public void Setup(AMovingActor movingActor, float movementSpeed = 0.0f)
    {
        foreach (IMovementFragment movementContext in movementFragments.Values)
        {
            movementContext.SetupMovement(movingActor, movementSpeed);
        }
        
        canMove = canMoveOnStart;
        
    } // end method
    
    /// <summary>
    /// Moves the active fragment 
    /// </summary>
    /// <param name="direction">The direction the movement should occur</param>
    /// <param name="delta">The delta time value</param>
    public void MoveActiveFragment(Vector2 direction, double delta = 0.0f)
    {
        if (!canMove) return;
        
        activeMovementFragment.Move(direction, delta);
        
    } // end method

    /// <summary>
    /// Sets the movement speed for the currently active fragment.
    /// </summary>
    /// <param name="movementSpeed">The new movement speed for the active fragment.</param>
    public void SetMovementSpeedOfActiveFragment(float movementSpeed)
    {
        activeMovementFragment?.SetMovementSpeed(movementSpeed);

    } // end method

    /// <summary>
    /// Sets the movement speed for all available movement fragments.
    /// </summary>
    /// <param name="movementSpeed">The new movement speed</param>
    public void SetMovementSpeedOfAllFragments(float movementSpeed)
    {
        foreach (IMovementFragment movementFragment in movementFragments.Values)
        {
            movementFragment.SetMovementSpeed(movementSpeed);
        }
        
    } // end method

    /// <summary>
    /// Sets the currently active movement fragment. If the MovementModule does not hold the movement fragment,
    /// returns false.
    /// </summary>
    /// <param name="movementType">The type of movement to be set</param>
    /// <returns>True if the movement fragment was properly set, otherwise false</returns>
    public bool TrySetMovementContext(EMovementType movementType)
    {
        if (movementFragments.TryGetValue(movementType, out IMovementFragment newMovementFragment))
        {
            // If there is an active movement fragment, unregister from its events.
            if (activeMovementFragment != null)
            {
                activeMovementFragment.UnregisterMovementStarted(HandleOnMovementStarted);
                activeMovementFragment.UnregisterMovementStopped(HandleOnMovementStopped);
            }
            
            activeMovementFragment = newMovementFragment;
            activeMovementFragment.RegisterForMovementStarted(HandleOnMovementStarted);
            activeMovementFragment.RegisterForMovementStopped(HandleOnMovementStopped);
            
            return true;
        }

        return false;

    } // end method

    /// <summary>
    /// Sets whether the module can move the fragment.
    /// </summary>
    /// <param name="movementEnabled">If true, the module can move the fragment. Otherwise false</param>
    public void ToggleMovementEnabled(bool movementEnabled)
    {
        canMove = movementEnabled;
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS
    
    /// <summary>
    /// Handles the MovementStarted event fired from the active fragment.
    /// </summary>
    /// <param name="context">An object reference to the caller</param>
    /// <param name="args">The event arguments</param>
    private void HandleOnMovementStarted(object context, EventArgs args)
    {
        OnMovementStarted?.Invoke(context, args);
        
    } // end method

    /// <summary>
    /// Handles the MovementStopped event fired from the active fragment.
    /// </summary>
    /// <param name="context">An object reference to the caller</param>
    /// <param name="args">The event arguments</param>
    private void HandleOnMovementStopped(object context, EventArgs args)
    {
        OnMovementEnded?.Invoke(context, args);
        
    } // end method
    
    #endregion
    
} // end class