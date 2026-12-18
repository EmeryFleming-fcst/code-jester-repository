using System;
using Chimera.Modules;
using Godot;
using Chimera.Statics;
namespace Chimera.Components;

/// <summary>
/// A class to be used by Texture buttons that are animated. It ensures that the animation is completed
/// before the event fires.
/// </summary>
public partial class CAnimatedTextureButton : CStaticTextureButton
{
    #region EVENTS

    public event EventHandler OnButtonAnimationEnded;
    
    #endregion
    
    #region EXPORT VARIABLES
    
    [Export] private AnimationPlayer animationPlayer;

    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        base._Ready();
        animationPlayer.AnimationFinished += HandleOnAnimationFinished;
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        base._ExitTree();
        animationPlayer.AnimationFinished -= HandleOnAnimationFinished;
        OnButtonAnimationEnded = null;
        
    } // end method

    #endregion
    
    #region PROTECTED METHODS
    
    /// <summary>
    /// Handler for the Pressed event fired by the button.
    /// </summary>
    protected override void HandleOnButtonPressed()
    {
        animationPlayer.Play(AnimationStatics.BUTTON_PRESSED);
        AudioModule.Instance.PlayButtonClickChannel(buttonPressedSound);
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Handler for the Animation Finished event fired by the button.
    /// </summary>
    /// <param name="animationName">The name of the animation that was finished</param>
    private void HandleOnAnimationFinished(StringName animationName)
    {
        OnButtonAnimationEnded?.Invoke(this, EventArgs.Empty);
        animationPlayer.Stop();
        
    } // end method
    
    #endregion

} // end class