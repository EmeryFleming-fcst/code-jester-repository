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
public partial class CInputModule : Node
{
    #region Private Variables

    private FrozenDictionary<EInputType, CInputContext> inputContexts;

    #endregion

    #region Godot Methods
    
    /// <summary>
    /// Called when the object is ready.
    /// </summary>
    public override void _Ready()
    {
        // Get all the child input nodes.
        Dictionary<EInputType, CInputContext> tempContexts = new();

        foreach (Node node in GetChildren())
        {
            if (node is CInputContext inputContext)
            {
                tempContexts.Add(inputContext.GetInputType(), inputContext);
            }
        }
        
        inputContexts = tempContexts.ToFrozenDictionary();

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
    public bool SubscribeToInputEvent(EInputType inputType, EInputExecutionType executionType, Action handler)
    {
        if (!inputContexts.TryGetValue(inputType, out var context)) return false;
        switch (executionType)
        {
            case EInputExecutionType.InputPressed:
                context.CInputPressed += handler;
                break;
            case EInputExecutionType.InputReleased:
                context.CInputReleased += handler;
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
    public bool UnSubscribeToInputEvent(EInputType inputType, EInputExecutionType executionType, Action handler)
    {
        if (!inputContexts.TryGetValue(inputType, out var context)) return false;
        switch (executionType)
        {
            case EInputExecutionType.InputPressed:
                context.CInputPressed -= handler;
                break;
            case EInputExecutionType.InputReleased:
                context.CInputReleased -= handler;
                break;
        }
            
        return true;

    } // end method
    
    #endregion
    
    #region Debug Methods

    /// <summary>
    /// Displays the content of the InputContexts dictionary.
    /// </summary>
    private void DisplayInputContexts()
    {
        foreach (KeyValuePair<EInputType, CInputContext> context in inputContexts)
        {
            GD.PrintS(context.Key, context.Value);
        }
        
    } // end method
    
    #endregion
    
} // end class
