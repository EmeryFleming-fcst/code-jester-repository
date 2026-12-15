using System;
using System.Collections.Generic;
using Chimera.Actors;
using Godot;
using Chimera.Enums;
using Chimera.Statics;
using Chimera.Utilities;
namespace Chimera.Controllers;

/// <summary>
/// 
/// </summary>
public partial class CharacterController : AMovingActor
{
    #region EVENTS

    public event EventHandler<int> OnEnemyCaptured; 
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private AnimationPlayer animator;
    [Export] private Area2D detectionArea;
    [Export] private Timer jumpPressedDelayTimer;
    [Export] private Timer areaDetectionDurationTimer;
    
    #endregion
    
    #region PRIVATE VARIABLES

    private TrackerController hairCounterpart;
    private Dictionary<(EInputType, EInputExecutionType), Action> inputBindings;
    private List<EInputType> queuedInputs;
    private EInputType? activeInputType;
    private bool canChangeDirection = true;
    private bool hasCaughtActor;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        UnbindAllInputTypes();
        inputBindings.Clear();
        queuedInputs.Clear();
        jumpPressedDelayTimer.Timeout -= HandleOnJumpPressedDelayTimerTimeout;
        areaDetectionDurationTimer.Timeout -= HandleOnAreaDetectionDurationTimerTimeout;
        detectionArea.BodyShapeEntered -= HandleOnBodyShapeEntered;
        OnEnemyCaptured = null;
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Initializes the character controller.
    /// </summary>
    public void Initialize(TrackerController counterpart)
    {
        hairCounterpart = counterpart;
        detectionArea.Monitoring = false;
        jumpPressedDelayTimer.Timeout += HandleOnJumpPressedDelayTimerTimeout;
        areaDetectionDurationTimer.Timeout += HandleOnAreaDetectionDurationTimerTimeout;
        detectionArea.BodyShapeEntered += HandleOnBodyShapeEntered;
        base.Initialize(Vector2.Zero);
        
    } // end method

    /// <summary>
    /// Enables the controller processes.
    /// </summary>
    public void EnableController()
    {
        inputBindings = new Dictionary<(EInputType, EInputExecutionType), Action>();
        queuedInputs = [];
        ToggleMovementEnabled(true);
        animator.Play(AnimationStatics.WALK);
        
    } // end method
    
    #endregion

    /// <inheritdoc/>
    public override void PhysicsProcess(double delta)
    {
        movementModule.Move(movementDirection, delta);
        
    } // end method

    /// <summary>
    /// Toggles movement for the actor.
    /// </summary>
    /// <param name="movementEnabled">True if the actor should move, otherwise false</param>
    public void ToggleMovementEnabled(bool movementEnabled)
    {
        movementModule.ToggleMovementEnabled(movementEnabled);
        movementDirection = Vector2.Zero;
        queuedInputs.Clear();
        activeInputType = null;
        
    } // end method

    /// <summary>
    /// A listener method to bind to movement input pressed actions.
    /// </summary>
    /// <param name="sender">The object that calls this method</param>
    /// <param name="args">The arguments passed by the object</param>
    public void HandleMovementInputPressed(object sender, InputTypeEventArgs args)
    {
        // Safety check to prevent duplicate key press registrations.
        if (args.InputType == activeInputType || queuedInputs.Contains(args.InputType)) return;

        if (activeInputType == null)
        {
            activeInputType = args.InputType;
            SetMovementDirection(args.InputType);
            return;
        }
        
        // Queue the input if a movement is already active.
        queuedInputs.Add(args.InputType);
        
    } // end method
    
    /// <summary>
    /// A listener method to bind to movement input released actions.
    /// </summary>
    /// <param name="sender">The object that calls this method</param>
    /// <param name="args">The arguments passed by the object</param>
    public void HandleMovementInputReleased(object sender, InputTypeEventArgs args)
    {
        // Ignore input releases outside the active one.
        if (args.InputType == activeInputType)
        {
            activeInputType = null;
            movementDirection = Vector2.Zero;
            
            // Activate any queued inputs
            if (queuedInputs.Count > 0)
            {
                int lastIndex = queuedInputs.Count - 1;
                
                activeInputType = queuedInputs[lastIndex];
                queuedInputs.RemoveAt(lastIndex);
                
                SetMovementDirection(activeInputType.Value);
            }
        }
        else
        {
            // Remove queued input.
            queuedInputs.Remove(args.InputType);
        }
        
    } // end method

    /// <summary>
    /// Handler for the OnJumpPressed event fired by the input controller.
    /// </summary>
    /// <param name="sender">The object that fired the signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    public void HandleOnJumpPressed(object sender, InputTypeEventArgs args)
    {
        jumpPressedDelayTimer.Start();
        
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
    
    #region Private Methods

    /// <summary>
    /// Sets the movement direction of the controller to the passed input type.
    /// </summary>
    /// <param name="inputType">The input type for the movement</param>
    private void SetMovementDirection(EInputType inputType)
    {
        switch (inputType)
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
        
    } // end method
    
    /// <summary>
    /// Handler for the timeout of the OnJumpPressedDelayTimer.
    /// </summary>
    private void HandleOnJumpPressedDelayTimerTimeout()
    {
        detectionArea.SetDeferred("monitoring", true);
        areaDetectionDurationTimer.Start();
        
    } // end method

    /// <summary>
    /// Handler for the timeout of AreaDetectionDurationTimer.
    /// </summary>
    private void HandleOnAreaDetectionDurationTimerTimeout()
    {
        detectionArea.SetDeferred("monitoring", false);
        hasCaughtActor = false;

    } // end method

    
    private void HandleOnBodyShapeEntered(Rid bodyRid, Node2D body, 
        long bodyShapeIndex, long localShapeIndex)
    {
        if (hasCaughtActor) return;
        
        ASubwoofer  subwoofer = body as ASubwoofer;

        if (subwoofer == null) return;
        
        hasCaughtActor = true;
        OnEnemyCaptured?.Invoke(this, subwoofer.ZIndex);
        subwoofer.TryKillActor(hairCounterpart);
        
    } // end method
    
    #endregion
    
} // end class