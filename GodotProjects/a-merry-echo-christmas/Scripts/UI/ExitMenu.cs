using Godot;
using System;

/// <summary>
/// A class used by an Exit Menu with a yes button and a no button.
/// </summary>
public partial class ExitMenu : CanvasLayer
{
    #region Events

    public event EventHandler OnReadyToExit;
    public event EventHandler OnExitStopped;
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private Button yesBtn;
    [Export] private Button noBtn;

    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        yesBtn.Pressed += HandleOnYesBtnPressed;
        noBtn.Pressed += HandleOnNoBtnPressed;
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        yesBtn.Pressed -= HandleOnYesBtnPressed;
        noBtn.Pressed -= HandleOnNoBtnPressed;
        OnReadyToExit = null;
        OnExitStopped = null;
        
        base._ExitTree();
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// A handler for the button pressed event fired by the yes button.
    /// </summary>
    private void HandleOnYesBtnPressed()
    {
        OnReadyToExit?.Invoke(this, EventArgs.Empty);
        
    } // end method

    /// <summary>
    /// A handler for the button pressed event fired by the no button.
    /// </summary>
    private void HandleOnNoBtnPressed()
    {
        OnExitStopped?.Invoke(this, EventArgs.Empty);
        
    } // end method
    
    #endregion

} // end class