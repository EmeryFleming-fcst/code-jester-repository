using Godot;
using System;
using Chimera.Enums;
namespace Chimera.Modules.Input;

/// <summary>
/// A fragment that listens to action presses and action releases.
/// </summary>
/// <remarks>Defaults to not listening for input. Call ToggleInputListening to enable</remarks>
public partial class FActionInputFragment : Node, IInputFragment
{
    #region Events

    public event EventHandler EInputPressed;
    public event EventHandler EInputReleased;
    
    #endregion
    
    #region Export Variables
    
    [Export] public EInputType InputType { get; set; }
    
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
        inputName = InputType.ToString();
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

    /// <summary>
    /// Called when the object exits the tree.
    /// </summary>
    public override void _ExitTree()
    {
        EInputPressed = null;
        EInputReleased = null;
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region Public Functions

    /// <summary>
    /// Toggle input listening for the class.
    /// </summary>
    /// <param name="isListening">Whether the class should listen to input or not</param>
    public void ToggleInputListening(bool isListening)
    {
        SetProcessUnhandledInput(isListening);
        
    } // end method
    
    #endregion
    
} // end class