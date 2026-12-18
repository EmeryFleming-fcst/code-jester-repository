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
    
    #region CONSTANT VARIABLES

    private const float MovementStopDelay = 0.1f;
    private const float MovementThreshold = 0.01f;
    
    #endregion
    
    #region EXPORT VARIABLES

    [ExportGroup("Components")]
    [Export] private AnimationPlayer animationPlayer;
    [Export] private AudioStreamPlayer2D clawAudioStreamPlayer;
    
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

    private Vector2 targetLastPosition;
    private Tween loweringTween;
    private AudioStream clawMove;
    private AudioStream clawLower;
    private AudioStream clawGrab;
    private bool canTrack;
    private float movementStopTimer;
    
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
        PreLoadAudioStreams();
        clawAudioStreamPlayer.Stream = clawMove;
        canTrack = true;
        targetLastPosition = targetToTrack.GlobalPosition;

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

        bool targetMoving =
            targetPosition.DistanceSquaredTo(targetLastPosition) > MovementThreshold;

        if (targetMoving)
        {
            movementStopTimer = MovementStopDelay;
            
            if(!clawAudioStreamPlayer.IsPlaying()) clawAudioStreamPlayer.Play();
        }
        else if (clawAudioStreamPlayer.IsPlaying())
        {
            movementStopTimer -= (float)GetPhysicsProcessDeltaTime();
            
            if(movementStopTimer <= 0) clawAudioStreamPlayer.Stop();
        }
        
        targetLastPosition = targetPosition;

    } // end method

    /// <summary>
    /// Tracks to a target over time.
    /// </summary>
    private void TrackToTargetOverTime()
    {
        canTrack = false;

        if (loweringTween != null && loweringTween.IsRunning()) return;
        
        loweringTween = GetTree().CreateTween();
        Vector2 startingPosition = GlobalPosition;

        loweringTween.TweenCallback(Callable.From(() =>
        {
            clawAudioStreamPlayer.Stop();
            clawAudioStreamPlayer.Stream = clawLower;
            clawAudioStreamPlayer.Play();

        }));
        
        // Tween to the target.
        loweringTween.TweenProperty(
            this,
            "global_position",
            new Vector2(
                lockXAxis ? target.GlobalPosition.X + xOffset : GlobalPosition.X,
                lockYAxis ? target.GlobalPosition.Y + yOffset : GlobalPosition.Y),
            tweenToDuration
            ).SetEase(Tween.EaseType.Out);

        // Fire an event whenever the tween is completed.
        loweringTween.TweenCallback(Callable.From(() =>
        {
            OnTargetReached?.Invoke(this, EventArgs.Empty);
            animationPlayer.Play(AnimationStatics.JUMP);
            clawAudioStreamPlayer.Stop();
            clawAudioStreamPlayer.Stream = clawGrab;
            clawAudioStreamPlayer.Play();
        }));
        
        // Add an interval
        loweringTween.TweenInterval(tweenIntervalDelay);
        
        // Fire an event whenever the tween starts returning to it's starting position.
        loweringTween.TweenCallback(Callable.From(() =>
        {
            OnTrackToTargetStartReturning?.Invoke(this, EventArgs.Empty);
            clawAudioStreamPlayer.Stop();
            clawAudioStreamPlayer.Stream = clawLower;
            clawAudioStreamPlayer.Play();
        }));
        
        // Return to the starting position.
        loweringTween.TweenProperty(
            this,
            "global_position",
            startingPosition,
            tweenFromDuration
            ).SetEase(Tween.EaseType.InOut);

        loweringTween.TweenCallback(Callable.From(() =>
        {
            canTrack = true;
            animationPlayer.Stop();
            OnTrackToTargetCompleted?.Invoke(this, EventArgs.Empty);
            clawAudioStreamPlayer.Stop();
            clawAudioStreamPlayer.Stream = clawMove;
            loweringTween = null;
        }));

        loweringTween.Play();
        
    } // end method

    /// <summary>
    /// Preloads the audio streams.
    /// </summary>
    private void PreLoadAudioStreams()
    {
        clawMove = GD.Load<AudioStream>("res://Assets/Audio/Claw_Move.wav");
        clawLower = GD.Load<AudioStream>("res://Assets/Audio/Claw_Lower.wav");
        clawGrab = GD.Load<AudioStream>("res://Assets/Audio/Claw_Reach_Target.wav");
        
    } // end method
    
    #endregion

} // end class