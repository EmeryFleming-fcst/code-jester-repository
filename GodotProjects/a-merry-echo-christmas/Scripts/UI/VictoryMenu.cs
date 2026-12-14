using Godot;
using System;

/// <summary>
/// A class used for a victory menu containing a return to menu button.
/// </summary>
public partial class VictoryMenu : CanvasLayer
{
    #region EVENTS
    
    public event EventHandler OnReadyToReturnToMainMenu;
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private Button mainMenuBtn;

    #endregion

    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        mainMenuBtn.Pressed += HandleMainMenuBtnPressed;
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        mainMenuBtn.Pressed += HandleMainMenuBtnPressed;
        OnReadyToReturnToMainMenu = null;
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Handler for the button pressed event
    /// fired from the Main Menu button.
    /// </summary>
    private void HandleMainMenuBtnPressed()
    {
        OnReadyToReturnToMainMenu?.Invoke(this, EventArgs.Empty);
        
    } // end method
    
    #endregion

} // end class