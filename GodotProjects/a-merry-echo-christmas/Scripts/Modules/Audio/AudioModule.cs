using Godot;

/// <summary>
/// A script module for handling audio.
/// </summary>
public partial class AudioModule : Node
{
    #region STATIC INSTANCES
    
    public static AudioModule Instance;
    
    #endregion
    
    #region EXPORT VARIABLES
    
    [ExportGroup("Audio Stream Player")]
    [Export] private AudioStreamPlayer notifyStreamPlayer;
    [Export] private AudioStreamPlayer musicStreamPlayer;
    [Export] private AudioStreamPlayer ambienceStreamPlayer;
    [Export] private AudioStreamPlayer footstepsStreamPlayer;
    [Export] private AudioStreamPlayer hoverStreamPlayer;
    [Export] private AudioStreamPlayer clickStreamPlayer;
    [Export] private AudioStreamPlayer boxStreamPlayer;
    [Export] private AudioStreamPlayer windowStreamPlayer;

    [ExportGroup("Fade Values")] 
    [Export] private float fadeInTime;
    [Export] private float fadeOutTime;
    
    #endregion

    #region GODOT METHODS
    
    /// <inheritdoc/>
    public override void _EnterTree()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            QueueFree();
        }
        
    } // end method
    
    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Plays the notify stream player.
    /// </summary>
    /// <param name="audioPath">The path of the audio to play</param>
    public void PlayNotify(string audioPath)
    {
        if (notifyStreamPlayer.Playing) return;
        
        notifyStreamPlayer.Stream = GD.Load<AudioStream>(audioPath);
        notifyStreamPlayer.Play();

    } // end method

    /// <summary>
    /// Plays the music stream player.
    /// </summary>
    /// <param name="isPlaying">True if the audio should play, false if it should stop</param>
    public void PlayMusic(bool isPlaying)
    {
        if (isPlaying)
        {
            FadeAudioIn(musicStreamPlayer);
        }
        else
        {
            FadeAudioOut(musicStreamPlayer);
        }
        
    } // end method
    
    /// <summary>
    /// Plays the ambience stream player.
    /// </summary>
    /// <param name="isPlaying">True if the audio should play, false if it should stop</param>
    public void PlayAmbience(bool isPlaying)
    {
        if (isPlaying)
        {
            FadeAudioIn(ambienceStreamPlayer);
        }
        else
        {
            FadeAudioOut(ambienceStreamPlayer);
        }
        
    } // end method
    
    /// <summary>
    /// Plays the footsteps stream player.
    /// </summary>
    /// <param name="isPlaying">True if the audio should play, false if it should stop</param>
    public void PlayFootsteps(bool isPlaying)
    {
        if (isPlaying)
        {
            footstepsStreamPlayer.Play();
        }
        else
        {
            footstepsStreamPlayer.Stop();
        }
        
    } // end method
    
    /// <summary>
    /// Plays the hover stream player.
    /// </summary>
    public void PlayHover()
    {
        hoverStreamPlayer.Play();
        
    } // end method
    
    /// <summary>
    /// Plays the click stream player.
    /// </summary>
    /// <param name="audioPath">The path of the audio to play</param>
    public void PlayClick(string audioPath)
    {
        if(clickStreamPlayer.IsPlaying()) return;
        clickStreamPlayer.Stream = GD.Load<AudioStream>(audioPath);
        clickStreamPlayer.Play();
        
    } // end method

    /// <summary>
    /// Plays the box stream player.
    /// </summary>
    /// <param name="audioPath">The path of the audio to play</param>
    public void PlayBox(string audioPath)
    {
        boxStreamPlayer.Stream = GD.Load<AudioStream>(audioPath);
        boxStreamPlayer.Play();
        
    } // end method

    /// <summary>
    /// Plays the window stream player.
    /// </summary>
    /// <param name="audioPath">The path of the audio to play</param>
    public void PlayWindow(string audioPath)
    {
        if (windowStreamPlayer.IsPlaying()) return;
        windowStreamPlayer.Stream = GD.Load<AudioStream>(audioPath);
        windowStreamPlayer.Play();

    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Fade the audio in.
    /// </summary>
    /// <param name="audioPlayer">The audio player to fade in</param>
    private void FadeAudioIn(AudioStreamPlayer audioPlayer)
    {
        Tween tween = GetTree().CreateTween();

        audioPlayer.VolumeDb = -40;
        audioPlayer.Play();
        tween.TweenProperty(audioPlayer, "volume_db", 0, fadeInTime);
        tween.Play();

    } // end method
    
    /// <summary>
    /// Fade the audio out.
    /// </summary>
    /// <param name="audioPlayer">The audio player to fade in</param>
    private void FadeAudioOut(AudioStreamPlayer audioPlayer)
    {
        Tween tween = GetTree().CreateTween();
        tween.TweenProperty(audioPlayer, "volume_db", -40, fadeOutTime);
        tween.TweenCallback(Callable.From(audioPlayer.Stop));
        tween.Play();

    } // end method
    
    #endregion
    
} // end class