using Godot;
using System;
using Chimera.Statics;

/// <summary>
/// A class used by a Pause Menu with a continue button and a return to menu button.
/// </summary>
public partial class PauseMenu : CanvasLayer
{
    #region EVENTS

    public event EventHandler OnYesPressed;
    public event EventHandler OnNoPressed;
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private TextureButton yesBtn;
    [Export] private TextureButton noBtn;
    [Export] private AnimationPlayer yesButtonAnimationPlayer;
    [Export] private AnimationPlayer noButtonAnimationPlayer;

    #endregion
    
    #region PRIVATE VARIABLES

    private bool isButtonPressed;
    
    #endregion

    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        yesBtn.Pressed += Yes;
        noBtn.Pressed += No;
        yesButtonAnimationPlayer.AnimationFinished += HandleOnYesAnimationFinished;
        noButtonAnimationPlayer.AnimationFinished += HandleOnNoAnimationFinished;

        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        yesBtn.Pressed -= Yes;
        noBtn.Pressed -= No;
        OnYesPressed = null;
        OnNoPressed = null;
        yesButtonAnimationPlayer.AnimationFinished -= HandleOnYesAnimationFinished;
        noButtonAnimationPlayer.AnimationFinished -= HandleOnNoAnimationFinished;
        yesButtonAnimationPlayer.Stop();
        noButtonAnimationPlayer.Stop();
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS
    
    /// <summary>
    /// Exits the game
    /// </summary>
    private void Yes()
    {
        if (isButtonPressed) return;
        
        yesButtonAnimationPlayer.Play(AnimationStatics.BUTTON_PRESSED);
        isButtonPressed = true;
        
    } // end method

    /// <summary>
    /// Unpauses the game
    /// </summary>
    private void No()
    {
        if(isButtonPressed) return;
        
        noButtonAnimationPlayer.Play(AnimationStatics.BUTTON_PRESSED);
        isButtonPressed = false;
        
    } // end method

    /// <summary>
    /// Handler for the On Animation Finished event fired by the yes animation player.
    /// </summary>
    /// <param name="animationName">The name of the animation</param>
    private void HandleOnYesAnimationFinished(StringName animationName)
    {
        OnYesPressed?.Invoke(this, EventArgs.Empty);
        isButtonPressed = false;

    } // end method
    
    /// <summary>
    /// Handles for the On Animation Finished event fired by the no animation player.
    /// </summary>
    /// <param name="animationName">The name of the animation</param>
    private void HandleOnNoAnimationFinished(StringName animationName)
    {
        OnNoPressed?.Invoke(this, EventArgs.Empty);
        isButtonPressed = false;
        
    } // end method
    
    #endregion

} // end class