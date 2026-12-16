using Godot;
using System;
using Chimera.Statics;

/// <summary>
/// A class used for a victory menu containing a return to menu button.
/// </summary>
public partial class VictoryMenu : CanvasLayer
{
    #region EVENTS
    
    public event EventHandler OnReadyToReturnToMainMenu;
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private TextureButton mainMenuBtn;
    [Export] private AnimationPlayer animationPlayer;

    #endregion

    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        mainMenuBtn.Pressed += HandleMainMenuBtnPressed;
        animationPlayer.AnimationFinished += HandleOnAnimationFinished;
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        mainMenuBtn.Pressed -= HandleMainMenuBtnPressed;
        animationPlayer.AnimationFinished -= HandleOnAnimationFinished;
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
        animationPlayer.Play(AnimationStatics.BUTTON_PRESSED);
        
    } // end method

    /// <summary>
    /// Handler for the AnimationFinished event fired by the animation player.
    /// </summary>
    /// <param name="animationName">The name of the animation</param>
    private void HandleOnAnimationFinished(StringName animationName)
    {
        OnReadyToReturnToMainMenu?.Invoke(this, EventArgs.Empty);
        animationPlayer.Stop();
        
    } // end method
    
    #endregion

} // end class