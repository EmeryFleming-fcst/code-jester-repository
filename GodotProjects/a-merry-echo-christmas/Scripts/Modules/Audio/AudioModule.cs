using System.Collections.Generic;
using Godot;
namespace Chimera.Modules;

/// <summary>
/// A script module for handling audio.
/// </summary>
public partial class AudioModule : Node
{
    #region STATIC INSTANCE
    
    public static AudioModule Instance { get; private set; }
    
    #endregion
    
    #region EXPORT VARIABLES
    
    [ExportGroup("AudioStream Players")]
    [Export] private AudioStreamPlayer notifyChannel;
    [Export] private AudioStreamPlayer notifyChannelTwo;
    [Export] private AudioStreamPlayer musicChannel;
    [Export] private AudioStreamPlayer ambienceChannel;
    [Export] private AudioStreamPlayer ambienceChannelTwo;
    [Export] private AudioStreamPlayer buttonHoverChannel;
    [Export] private AudioStreamPlayer buttonClickChannel;
    [Export] private AudioStreamPlayer buttonTickChannel;
    [Export] private AudioStreamPlayer userInterfaceWindowChannel;
    
    #endregion
    
    #region PRIVATE VARIABLES

    private readonly Dictionary<string, AudioStream> audioCache = new();
    private float ambienceChannelMaxVolume;
    private float ambienceChannelTwoMaxVolume;
    private float musicChannelMaxVolume;
    
    #endregion

    #region GODOT METHODS
    
    /// <inheritdoc/>
    public override void _Ready()
    {
        if (Instance != null && Instance != this)
        {
            QueueFree();
            return;
        }

        Instance = this;
        
        ambienceChannelMaxVolume = ambienceChannel.VolumeDb;
        ambienceChannelTwoMaxVolume = ambienceChannelTwo.VolumeDb;
        musicChannelMaxVolume = musicChannel.VolumeDb;
        
        base._Ready();

    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Preloads audio streams based on the provided paths.
    /// </summary>
    /// <param name="audioPaths">The paths of the sounds to be preloaded</param>
    public void PreloadAudioStreams(string[] audioPaths)
    {
        foreach (string audioPath in audioPaths)
        {
            if (audioCache.ContainsKey(audioPath)) continue;
            
            AudioStream audioStream = GD.Load<AudioStream>(audioPath);
            if(audioStream != null) audioCache.Add(audioPath, audioStream);
        }
        
    } // end method

    /// <summary>
    /// Flushes all the cached audio streams.
    /// </summary>
    public void FlushAllCachedAudioStreams()
    {
        audioCache.Clear();
        
    } // end method

    /// <summary>
    /// Plays a sound through the notify channel.
    /// </summary>
    /// <param name="audioPath">The path of the sound to be played</param>
    /// <param name="overrideSound">If true, any audio actively playing will be overridden</param>
    public void PlayNotifyChannel(string audioPath, bool overrideSound = false)
    {
        if (notifyChannel.Playing && !overrideSound) return;
        
        notifyChannel.Stream = TryGetAudio(audioPath);
        notifyChannel.Play();

    } // end method

    /// <summary>
    /// Stops the notify channel.
    /// </summary>
    public void StopNotifyChannel()
    {
        if (!notifyChannel.Playing) return;
        notifyChannel.Stop();

    } // end method
    
    /// <summary>
    /// Plays the box stream player.
    /// </summary>
    /// <param name="audioPath">The path of the sound to be played</param>
    /// <param name="overrideSound">If true, any audio actively playing will be overridden</param>
    public void PlayNotifyChannelTwo(string audioPath, bool overrideSound = false)
    {
        if (notifyChannel.Playing && !overrideSound) return;
        
        notifyChannelTwo.Stream = TryGetAudio(audioPath);
        notifyChannelTwo.Play();
        
    } // end method

    /// <summary>
    /// Stops the notify two channel.
    /// </summary>
    public void StopNotifyChannelTwo()
    {
        if (!notifyChannelTwo.Playing) return;
        notifyChannelTwo.Stop();
        
    } // end method

    /// <summary>
    /// Plays a sound through the music channel 
    /// </summary>
    /// <param name="playStatus">True if the audio should play, false if it should stop</param>
    /// <param name="fadeTime">The amount of time it should take for the audio to fade</param>
    public void PlayMusicChannel(bool playStatus, float fadeTime = 0.0f)
    {
        if (playStatus)
        {
            FadeAudioIn(musicChannel, fadeTime, musicChannelMaxVolume);
        }
        else
        {
            FadeAudioOut(musicChannel, fadeTime);
        }
        
    } // end method

    /// <summary>
    /// Plays a sound through the ambience channel
    /// </summary>
    /// <param name="playStatus">True if the audio should play, false if it should stop</param>
    /// <param name="fadeTime">The amount of time it should take for the audio to fade</param>
    public void PlayAmbienceChannel(bool playStatus, float fadeTime = 0.0f)
    {
        if (playStatus)
        {
            FadeAudioIn(ambienceChannel, fadeTime, ambienceChannelMaxVolume);
        }
        else
        {
            FadeAudioOut(ambienceChannel, fadeTime);
        }
        
    } // end method
    
    /// <summary>
    /// Plays a sound through the second ambience channel
    /// </summary>
    /// <param name="playStatus">True if the audio should play, false if it should stop</param>
    /// <param name="fadeTime">The amount of time it should take for the audio to fade</param>
    public void PlayAmbienceChannelTwo(bool playStatus, float fadeTime = 0.0f)
    {
        
        if (playStatus)
        {
            FadeAudioIn(ambienceChannelTwo, fadeTime, ambienceChannelTwoMaxVolume);
        }
        else
        {
            FadeAudioOut(ambienceChannelTwo, fadeTime);
        }
        
    } // end method
    
    /// <summary>
    /// Plays a sound through the Button Hover channel
    /// </summary>
    /// <param name="audioPath">The path of the sound to be played</param>
    /// <param name="overrideSound">If true, any audio actively playing will be overridden</param>
    public void PlayButtonHoverChannel(string audioPath, bool overrideSound = false)
    {
        if (buttonHoverChannel.Playing && !overrideSound) return;
        
        //buttonHoverChannel.Stream = TryGetAudio(audioPath);
        buttonHoverChannel.Play();
        
    } // end method
    
    /// <summary>
    /// Plays a sound through the Button Click channel
    /// </summary>
    /// <param name="audioPath">The path of the sound to be played</param>
    /// <param name="overrideSound">If true, any audio actively playing will be overridden</param>
    public void PlayButtonClickChannel(string audioPath, bool overrideSound = false)
    {
        if(buttonClickChannel.IsPlaying() && !overrideSound) return;
        
        //buttonClickChannel.Stream = TryGetAudio(audioPath);
        buttonClickChannel.Play();
        
    } // end method

    /// <summary>
    /// Plays a sound through the button tick channel
    /// </summary>
    /// <param name="overrideSound">If true, any audio actively playing will be overridden</param>
    public void PlayButtonTickChannel(bool overrideSound = false)
    {
        if(buttonTickChannel.IsPlaying() && !overrideSound) return;
        buttonTickChannel.Play();
        
    } // end method

    /// <summary>
    /// Plays a sound through the user interface window channel
    /// </summary>
    /// <param name="audioPath">The path of the sound to be played</param>
    /// <param name="overrideSound">If true, any audio actively playing will be overridden</param>
    public void PlayUserInterfaceWindowChannel(string audioPath, bool overrideSound = false)
    {
        if (userInterfaceWindowChannel.IsPlaying() && !overrideSound) return;
        
        userInterfaceWindowChannel.Stream = TryGetAudio(audioPath);
        userInterfaceWindowChannel.Play();

    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Fade the audio in over a specified amount of time.
    /// </summary>
    /// <param name="audioPlayer">The audio player to fade in</param>
    /// <param name="fadeTime">The amount of time it takes to fade the audio in</param>
    /// <param name="targetVolume">The volume the audio fade-in should be targeted towards</param>
    private void FadeAudioIn(AudioStreamPlayer audioPlayer, float fadeTime, float targetVolume)
    {
        if(audioPlayer.IsPlaying()) return;
        
        audioPlayer.VolumeDb = -40;
        audioPlayer.Play();
        Tween tween = GetTree().CreateTween();
        tween.TweenProperty(audioPlayer, "volume_db", targetVolume, fadeTime);
        
    } // end method

    /// <summary>
    /// Fade the audio out over a specified amount of time.
    /// </summary>
    /// <param name="audioPlayer">The audio player to fade in</param>
    /// <param name="fadeTime">The amount of time it takes to fade the audio out</param>
    private void FadeAudioOut(AudioStreamPlayer audioPlayer, float fadeTime)
    {
        if(!audioPlayer.IsPlaying()) return;
        
        Tween tween = GetTree().CreateTween();
        tween.TweenProperty(audioPlayer, "volume_db", -40, fadeTime);
        tween.TweenCallback(Callable.From(audioPlayer.Stop));

    } // end method

    /// <summary>
    /// Trys to get the audio specified by the audioPath.
    /// </summary>
    /// <param name="audioPath">The path to the audio being retrieved</param>
    /// <returns>An Audio stream of the audio. If the audio was not found, returns null</returns>
    private AudioStream TryGetAudio(string audioPath)
    {
        if(audioCache.TryGetValue(audioPath, out AudioStream audioStream)) return audioStream;
        
        audioStream = GD.Load<AudioStream>(audioPath);
        
        if(audioStream != null) audioCache.Add(audioPath, audioStream);
        
        return audioStream;
        
    } // end method
    
    #endregion
    
} // end class