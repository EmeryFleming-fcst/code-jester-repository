using Godot;
namespace Chimera.Animations;

/// <summary>
/// An animation component used for one-off animations that can loop.
/// </summary>
public partial class CAnimatorComponent : Node
{
    #region EXPORT VARIABLES
    
    [Export] private AnimationPlayer animationPlayer;
    [Export] private string animationName;
    [Export] private bool playOnStart;
    [Export] private bool loop;
    
    #endregion
    
    #region PRIVATE VARIABLES

    private Animation animation;
    
    #endregion
    
    #region GODOT METHODS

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
    
    #region PUBLIC METHODS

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