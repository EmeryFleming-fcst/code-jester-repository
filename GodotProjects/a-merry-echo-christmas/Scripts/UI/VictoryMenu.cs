using Godot;
using System;
using Chimera.Components;

/// <summary>
/// A class used for a victory menu containing a return to menu button.
/// </summary>
public partial class VictoryMenu : CanvasLayer
{
    #region EVENTS
    
    public event EventHandler OnReadyToReturnToMainMenu;
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private CAnimatedTextureButton mainMenuBtn;

    #endregion

    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        mainMenuBtn.OnButtonAnimationEnded += HandleOnMainMenuButtonAnimationEnded;
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        mainMenuBtn.OnButtonAnimationEnded -= HandleOnMainMenuButtonAnimationEnded;
        OnReadyToReturnToMainMenu = null;
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PRIVATE METHODS
    
    private void HandleOnMainMenuButtonAnimationEnded(object sender, EventArgs args)
    {
        OnReadyToReturnToMainMenu?.Invoke(this, args);
        
    } // end method
    
    #endregion

} // end class