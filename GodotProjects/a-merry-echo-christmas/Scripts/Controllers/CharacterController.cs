using System;
using System.Collections.Generic;
using Chimera.Actors;
using Godot;
using Chimera.Enums;
using Chimera.Utilities;

namespace Chimera.Controllers;

public partial class CharacterController : AMovingActor
{
    #region PRIVATE VARIABLES

    private Dictionary<(EInputType, EInputExecutionType), Action> inputBindings;
    private bool canChangeDirection = true;
    private EInputType activeInputType;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        inputBindings = new();
        base._Ready();

    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        UnbindAllInputTypes();
        base._ExitTree();
        
    } // end method

    #endregion

    /// <inheritdoc/>
    public override void PhysicsProcess(double delta)
    {
        movementModule.MoveActiveFragment(movementDirection, delta);
        
    } // end method

    /// <summary>
    /// Toggles movement for the actor.
    /// </summary>
    /// <param name="movementEnabled">True if the actor should move, otherwise false</param>
    public void ToggleMovementEnabled(bool movementEnabled)
    {
        movementModule.ToggleMovementEnabled(movementEnabled);
        
    } // end method

    /// <summary>
    /// A listener method to bind to movement input pressed actions.
    /// </summary>
    /// <param name="sender">The object that calls this method</param>
    /// <param name="args">The arguments passed by the object</param>
    public void HandleMovementInputPressed(object sender, InputTypeEventArgs args)
    {
        //if (!canChangeDirection) return;

        switch (args.InputType)
        {
            case EInputType.MoveLeft:
                movementDirection = Vector2.Left;
                activeInputType = EInputType.MoveLeft;
                break;
            case EInputType.MoveRight:
                movementDirection = Vector2.Right;
                activeInputType = EInputType.MoveRight;
                break;
            case EInputType.MoveUp:
                movementDirection = Vector2.Up;
                activeInputType = EInputType.MoveUp;
                break;
            case EInputType.MoveDown:
                movementDirection = Vector2.Down;
                activeInputType = EInputType.MoveDown;
                break;
        }
        
        //canChangeDirection = false;

    } // end method
    
    /// <summary>
    /// A listener method to bind to movement input released actions.
    /// </summary>
    /// <param name="sender">The object that calls this method</param>
    /// <param name="args">The arguments passed by the object</param>
    public void HandleMovementInputReleased(object sender, InputTypeEventArgs args)
    {
        //if (args.InputType != activeInputType) return;
        
        movementDirection = Vector2.Zero;
        //canChangeDirection = true;
        
    } // end method

    /// <summary>
    /// Binds the passed subscription and unsubscription actions.
    /// </summary>
    /// <param name="subscribe">The subscription action to bind</param>
    /// <param name="unsubscribe">The unsubscription action to bind</param>
    /// <param name="inputType">The InputType the actions are bound to</param>
    /// <param name="inputExecutionType">The InputExecutionType the actions are bound to</param>
    public void BindInputType(Action subscribe, Action unsubscribe, EInputType inputType,
        EInputExecutionType inputExecutionType)
    {
        // Attempt to unbind.
        UnbindInputType(inputType, inputExecutionType);

        subscribe();
        
        inputBindings[(inputType, inputExecutionType)] = unsubscribe;

    } // end method

    /// <summary>
    /// Unbind an input type if it is bound.
    /// </summary>
    /// <param name="inputType">The type of input to unbind</param>
    /// <param name="inputExecutionType">The type of input execution to unbind</param>
    public void UnbindInputType(EInputType inputType, EInputExecutionType inputExecutionType)
    {
        if (!inputBindings.TryGetValue((inputType, inputExecutionType), out Action unsubscribe)) return;
        
        unsubscribe();
        
        inputBindings.Remove((inputType, inputExecutionType));

    } // end method

    /// <summary>
    /// Unbinds all the connected input bindings.
    /// </summary>
    public void UnbindAllInputTypes()
    {
        foreach (Action unsubscription in inputBindings.Values)
        {
            unsubscription();
        }
        
        inputBindings.Clear();
        
    } // end method
    
} // end class