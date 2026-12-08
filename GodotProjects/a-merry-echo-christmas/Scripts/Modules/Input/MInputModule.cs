using Godot;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using Chimera.Enums;
namespace Chimera.Modules.Input;

/// <summary>
/// A Module used to hold and reference the different possible Input Events that should
/// be listened for.
/// </summary>
public partial class MInputModule : Node
{
    #region Private Variables

    private FrozenDictionary<EInputType, FInputFragment> inputFragments;

    #endregion

    #region Godot Methods
    
    /// <summary>
    /// Called when the object is ready.
    /// </summary>
    public override void _Ready()
    {
        // Get all the child input nodes.
        Dictionary<EInputType, FInputFragment> tempContexts = new();

        foreach (Node node in GetChildren())
        {
            if (node is FInputFragment inputContext)
            {
                tempContexts.Add(inputContext.GetInputType(), inputContext);
            }
        }
        
        inputFragments = tempContexts.ToFrozenDictionary();
        tempContexts.Clear();

    } // end method
    
    #endregion

    #region Public Methods
    
    /// <summary>
    /// Subscribes to an input event belong to the selected input type.
    /// </summary>
    /// <param name="inputType">The name of the input event</param>
    /// <param name="executionType">The type of event</param>
    /// <param name="handler">The callback function</param>
    /// <returns>True if the subscription succeeded, otherwise false</returns>
    public bool SubscribeToInputEvent(EInputType inputType, EInputExecutionType executionType, EventHandler handler)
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
    public bool UnSubscribeToInputEvent(EInputType inputType, EInputExecutionType executionType, EventHandler handler)
    {
        if (!inputFragments.TryGetValue(inputType, out var context)) return false;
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
        foreach (FInputFragment fragment in inputFragments.Values)
        {
            fragment.ToggleInputListening(processingEnabled);
        }
        
    } // end method

    /// <summary>
    /// Toggles the input processing for the specified input fragment.
    /// </summary>
    /// <param name="inputType"></param>
    /// <param name="processingEnabled"></param>
    public bool ToggleInputProcessing(EInputType inputType, bool processingEnabled)
    {
        if (!inputFragments.TryGetValue(inputType, out FInputFragment fragment)) return false;
        
        fragment.ToggleInputListening(processingEnabled);
        return true;

    } // end method
    
    #endregion
    
    #region Protected Methods

    /// <summary>
    /// Disposal method override
    /// </summary>
    /// <param name="disposing">True if the object is actively disposing</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ToggleAllInputProcessing(false);
            inputFragments = null;
        }
        
        base.Dispose(disposing);
        
    } // end method
    
    #endregion
    
    #region Debug Methods

    /// <summary>
    /// Displays the content of the InputContexts dictionary.
    /// </summary>
    private void DisplayInputContexts()
    {
        foreach (KeyValuePair<EInputType, FInputFragment> context in inputFragments)
        {
            GD.PrintS(context.Key, context.Value);
        }
        
    } // end method
    
    #endregion
    
} // end class
