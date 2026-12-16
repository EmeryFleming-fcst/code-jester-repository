using System;
using Godot;
using Chimera.Statics;
namespace Chimera.Components;

/// <summary>
/// A class to be used by Texture buttons that are animated. It ensures that the animation is completed
/// before the event fires.
/// </summary>
public partial class CAnimatedTextureButton : TextureButton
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
        Pressed += HandleOnButtonPressed;
        animationPlayer.AnimationFinished += HandleOnAnimationFinished;
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        Pressed -= HandleOnButtonPressed;
        animationPlayer.AnimationFinished -= HandleOnAnimationFinished;
        OnButtonAnimationEnded = null;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Handler for the Pressed event fired by the button.
    /// </summary>
    private void HandleOnButtonPressed()
    {
        animationPlayer.Play(AnimationStatics.BUTTON_PRESSED);
        
    } // end method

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