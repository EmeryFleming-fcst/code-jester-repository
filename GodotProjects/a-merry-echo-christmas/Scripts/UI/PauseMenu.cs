using Godot;
using System;
using Chimera.Components;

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

    [Export] private CAnimatedTextureButton yesBtn;
    [Export] private CAnimatedTextureButton noBtn;

    #endregion

    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        yesBtn.OnButtonAnimationEnded += HandleOnYesButtonAnimationFinished;
        noBtn.OnButtonAnimationEnded += HandleOnNoButtonAnimationFinished;

        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        yesBtn.OnButtonAnimationEnded -= HandleOnYesButtonAnimationFinished;
        noBtn.OnButtonAnimationEnded -= HandleOnNoButtonAnimationFinished;
        OnYesPressed = null;
        OnNoPressed = null;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PRIVATE METHODS
    
    /// <summary>
    /// Handlers for the OnButtonAnimationFinished event fired by the yes button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnYesButtonAnimationFinished(object sender, EventArgs args)
    {
        OnYesPressed?.Invoke(this, EventArgs.Empty);

    } // end method
    
    /// <summary>
    /// Handlers for the OnButtonAnimationFinished event fired by the no button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnNoButtonAnimationFinished(object sender, EventArgs args)
    {
        OnNoPressed?.Invoke(this, EventArgs.Empty);
        
    } // end method
    
    #endregion

} // end class