using Godot;
namespace Chimera.Animations;

/// <summary>
/// An animation class used for one-off animations that can loop.
/// </summary>
public partial class CAnimator : Node
{
    #region Export Variables
    
    [Export] private AnimationPlayer animationPlayer;
    [Export] private string animationName;
    [Export] private bool playOnStart;
    [Export] private bool loop;
    
    #endregion
    
    #region Private Variables

    private Animation animation;
    
    #endregion
    
    #region Godot Methods

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        animation = animationPlayer.GetAnimation(animationName);
        animation?.SetLoopMode(loop ? Animation.LoopModeEnum.Linear: Animation.LoopModeEnum.None);

        if (!playOnStart) return;
        PlayAnimation();

    } // end method

    #endregion
    
    #region Public Methods

    /// <summary>
    /// Plays the animation attached to the animation player.
    /// </summary>
    public void PlayAnimation()
    {
        animationPlayer.Play(animationName);
            
    } // end method

    /// <summary>
    /// Stops the currently active animation.
    /// </summary>
    public void StopAnimation()
    {
        animationPlayer.Stop();
        
    } // end method

    #endregion

} // end class