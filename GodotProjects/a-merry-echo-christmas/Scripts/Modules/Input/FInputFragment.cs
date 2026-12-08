using Godot;
using System;
using Chimera.Enums;
namespace Chimera.Modules.Input;

/// <summary>
/// A class that holds the fragment for a type of input,
/// along with the events that are fired when they are triggered.
/// </summary>
public partial class FInputFragment : Node
{
    #region Events

    public event EventHandler EInputPressed;
    public event EventHandler EInputReleased;
    
    #endregion
    
    #region Export Variables
    
    [Export] private EInputType inputType;
    
    #endregion
    
    #region Private Variables

    private string inputName;
    
    #endregion
    
    #region Godot Functions

    /// <summary>
    /// Called when the object is ready.
    /// </summary>
    public override void _Ready()
    {
        inputName = inputType.ToString();
        ToggleInputListening(false);
        
    } // end method

    /// <summary>
    /// Handles the Godot events from the fired Input and triggers
    /// the associated C# events.
    /// </summary>
    /// <param name="event">The event fired from Godot</param>
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(inputName))
        {
            EInputPressed?.Invoke(this, EventArgs.Empty);
        }

        if (@event.IsActionReleased(inputName))
        {
            EInputReleased?.Invoke(this, EventArgs.Empty);
        }
        
    } // end method

    #endregion
    
    #region Public Functions

    /// <summary>
    /// Gets the input type of the input context.
    /// </summary>
    /// <returns>An EInputType of the input context</returns>
    public EInputType GetInputType()
    {
        return inputType;
        
    } // end method
    
    /// <summary>
    /// Toggle input listening for the class.
    /// </summary>
    /// <param name="isListening">Whether the class should listen to input or not</param>
    public void ToggleInputListening(bool isListening)
    {
        SetProcessUnhandledInput(isListening);
        
    } // end method
    
    #endregion
    
    #region Protected Functions

    /// <summary>
    /// Disposes the object.
    /// </summary>
    /// <param name="disposing">If the object is being disposed</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            EInputPressed = null;
            EInputReleased = null;
        }
        
        base.Dispose(disposing);
        
    } // end method

    #endregion
    
} // end class