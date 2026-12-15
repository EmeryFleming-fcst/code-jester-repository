using Godot;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using Chimera.Enums;
using Chimera.Utilities;

namespace Chimera.Modules.Input;

/// <summary>
/// A Module used to hold and reference the different possible Input Events that should be listened for.
/// </summary>
/// <remarks>MovementDirection should only be updated if there is a FMoveInputFragment</remarks>
public partial class MInputModule : Node
{
    #region EXPORT VARIABLES

    public Vector2 MovementDirection { get; set; }

    #endregion
    
    #region PRIVATE VARIABLES

    private FrozenDictionary<EInputType, FActionInputFragment> inputFragments;
    private FMoveInputFragment moveInputFragment;

    #endregion

    #region GODOT METHODS
    
    /// <inheritdoc/>
    public override void _Ready()
    {
        // Get all the child input nodes.
        Dictionary<EInputType, FActionInputFragment> tempContexts = new();

        foreach (Node node in GetChildren())
        {
            if (node is FActionInputFragment inputContext)
            {
                tempContexts.Add(inputContext.InputType, inputContext);
            }
            else if (node is FMoveInputFragment moveInput)
            {
                moveInput.Setup(this);
                moveInputFragment = moveInput;
            }
        }
        
        inputFragments = tempContexts.ToFrozenDictionary();
        tempContexts.Clear();

    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        ToggleAllInputProcessing(false);
        
        inputFragments = null;
        moveInputFragment = null;
        base._ExitTree();
        
    } // end method

    #endregion

    #region PUBLIC METHODS
    
    /// <summary>
    /// Subscribes to an input event belonging to the selected input type.
    /// </summary>
    /// <param name="inputType">The name of the input event</param>
    /// <param name="executionType">The type of event</param>
    /// <param name="handler">The callback function</param>
    /// <returns>True if the subscription succeeded, otherwise false</returns>
    public bool SubscribeToInputEvent(EInputType inputType, EInputExecutionType executionType, EventHandler<InputTypeEventArgs> handler)
    {
        if (!inputFragments.TryGetValue(inputType, out var context)) return false;
        switch (executionType)
        {
            case EInputExecutionType.InputPressed:
                context.EInputPressed += handler;
                break;
            case EInputExecutionType.InputReleased:
                context.EInputReleased += handler;
                break;
        }
            
        return true;

    } // end method
    
    /// <summary>
    /// Unsubscribes to an input event belong to the selected input type.
    /// </summary>
    /// <param name="inputType">The name of the input event</param>
    /// <param name="executionType">The type of event</param>
    /// <param name="handler">The callback function</param>
    /// <returns>True if successfully unsubscribed, otherwise false</returns>
    public bool UnSubscribeToInputEvent(EInputType inputType, EInputExecutionType executionType, EventHandler<InputTypeEventArgs> handler)
    {
        if (inputFragments == null || !inputFragments.TryGetValue(inputType, out var context)) return false;
        switch (executionType)
        {
            case EInputExecutionType.InputPressed:
                context.EInputPressed -= handler;
                break;
            case EInputExecutionType.InputReleased:
                context.EInputReleased -= handler;
                break;
        }
            
        return true;

    } // end method

    /// <summary>
    /// Toggles all input processing.
    /// </summary>
    /// <param name="processingEnabled">True if the processing is enabled, false if it's disabled</param>
    public void ToggleAllInputProcessing(bool processingEnabled)
    {
        if (inputFragments == null) return;
        
        foreach (FActionInputFragment fragment in inputFragments.Values)
        {
            fragment.ToggleInputListening(processingEnabled);
        }

        moveInputFragment?.ToggleInputListening(processingEnabled);

    } // end method

    /// <summary>
    /// Toggles the input processing for the specified input fragment.
    /// </summary>
    /// <param name="inputType">The type of input to toggle</param>
    /// <param name="processingEnabled">True if the processing should be enabled</param>
    public bool ToggleInputProcessing(EInputType inputType, bool processingEnabled)
    {
        if (moveInputFragment != null && inputType == moveInputFragment.InputType)
        {
            moveInputFragment.ToggleInputListening(processingEnabled);
            return true;
        }
        
        if (!inputFragments.TryGetValue(inputType, out FActionInputFragment fragment)) return false;
        fragment.ToggleInputListening(processingEnabled);
        
        return true;

    } // end method
    
    #endregion
    
    #region DEBUG METHODS

    /// <summary>
    /// Displays the content of the InputContexts dictionary.
    /// </summary>
    private void DisplayInputContexts()
    {
        foreach (KeyValuePair<EInputType, FActionInputFragment> context in inputFragments)
        {
            GD.PrintS(context.Key, context.Value);
        }
        
    } // end method
    
    #endregion
    
} // end class
