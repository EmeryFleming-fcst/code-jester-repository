using System;
using Chimera.Enums;
using Chimera.Modules.Processing;
using Chimera.Statics;
using Godot;
namespace Chimera.Controllers;

/// <summary>
/// A tracking controller that tracks a specified target at a certain distance.
/// </summary>
public partial class TrackerController : Node2D, IProcessingFragment
{
    #region EVENTS

    public event EventHandler OnTargetReached;
    public event EventHandler OnTrackToTargetStartReturning;
    public event EventHandler OnTrackToTargetCompleted;
    
    #endregion
    
    #region EXPORT VARIABLES

    [ExportGroup("Components")]
    [Export] private AnimationPlayer animationPlayer;
    
    [ExportGroup("Processing Settings")]
    [Export] private EProcessingFragmentType processingFragmentType;
    
    [ExportGroup("Tracking Settings")]
    [Export] private Node2D target;
    [Export] private bool lockXAxis;
    [Export] private bool lockYAxis;
    [Export] private float xOffset;
    [Export] private float yOffset;
    
    [ExportGroup("Tween Settings")]
    [Export] private float tweenToDuration;
    [Export] private float tweenIntervalDelay;
    [Export] private float tweenFromDuration;
    
    #endregion
    
    #region PRIVATE VARIABLES
    
    private bool canTrack;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        OnTargetReached = null;
        OnTrackToTargetCompleted = null;
        animationPlayer.Stop();
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region INTERFACE METHODS
    
    /// <summary>
    /// Not Implemented
    /// </summary>
    /// <param name="delta">The delta time variable</param>
    public void Process(double delta) {} // end method

    /// <inheritdoc/>
    public void PhysicsProcess(double delta)
    {
        if (!canTrack) return;
        Track();
        
    } // end method
    
    /// <inheritdoc/>
    public EProcessingFragmentType GetProcessingFragmentType()
    {
        return processingFragmentType;
        
    } // end method
    
    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Initializes the 
    /// </summary>
    /// <param name="targetToTrack">The target to apply tracking to</param>
    public void Initialize(Node2D targetToTrack)
    {
        target = targetToTrack;
        canTrack = true;

    } // end method
    
    /// <summary>
    /// Track to the target as an optional event response.
    /// </summary>
    /// <param name="sender">The object firing the event</param>
    /// <param name="args">The arguments passed by the event</param>
    public void TrackToTargetWithEvent(object sender, EventArgs args)
    {
        TrackToTargetOverTime();
        
    } // end method
    
    #endregion

    #region PRIVATE METHODS

    /// <summary>
    /// Tracks the target.
    /// </summary>
    private void Track()
    {
        Vector2 targetPosition = target.GlobalPosition;
        
        GlobalPosition = new Vector2(
            lockXAxis ? GlobalPosition.X : targetPosition.X + xOffset,
            lockYAxis ? GlobalPosition.Y : targetPosition.Y + yOffset
        );
        
    } // end method

    /// <summary>
    /// Tracks to a target over time.
    /// </summary>
    private void TrackToTargetOverTime()
    {
        canTrack = false;
        
        Tween tween = GetTree().CreateTween();
        Vector2 startingPosition = GlobalPosition;
        
        // Tween to the target.
        tween.TweenProperty(
            this,
            "global_position",
            new Vector2(
                lockXAxis ? target.GlobalPosition.X + xOffset : GlobalPosition.X,
                lockYAxis ? target.GlobalPosition.Y + yOffset : GlobalPosition.Y),
            tweenToDuration
            ).SetEase(Tween.EaseType.Out);

        // Fire an event whenever the tween is completed.
        tween.TweenCallback(Callable.From(() =>
        {
            OnTargetReached?.Invoke(this, EventArgs.Empty);
            animationPlayer.Play(AnimationStatics.JUMP);
        }));
        
        // Add an interval
        tween.TweenInterval(tweenIntervalDelay);
        
        // Fire an event whenever the tween starts returning to it's starting position.
        tween.TweenCallback(Callable.From(() =>
        {
            OnTrackToTargetStartReturning?.Invoke(this, EventArgs.Empty);
        }));
        
        // Return to the starting position.
        tween.TweenProperty(
            this,
            "global_position",
            startingPosition,
            tweenFromDuration
            ).SetEase(Tween.EaseType.InOut);

        tween.TweenCallback(Callable.From(() =>
        {
            canTrack = true;
            animationPlayer.Stop();
            OnTrackToTargetCompleted?.Invoke(this, EventArgs.Empty);
        }));

        tween.Play();
        
    } // end method
    
    #endregion

} // end class