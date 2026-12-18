using Godot;
using System;
using Chimera.Components;
using Chimera.Modules;
using Chimera.Statics;
using Chimera.Utilities;
namespace Chimera.UI;

/// <summary>
/// A class used by the art system menu to display information about
/// art, the artist, and the commissioner.
/// </summary>
public partial class ArtMenu : CanvasLayer
{
    #region EVENTS

    public event EventHandler OnReadyToClose;

    #endregion
    
    #region CONSTANT VARIABLES

    private const string CommissionerSuffix = "Commissioner: ";
    private const string ArtistSuffix = "Artist: ";
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private TextureRect artTexture;
    [Export] private Label commissionerName;
    [Export] private Label artistName;
    [Export] private CAnimatedTextureButton returnBtn;
    [Export] private AnimationPlayer presentAnimationPlayer;
    [Export] private AnimationPlayer artworkAnimationPlayer;

    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        returnBtn.OnButtonAnimationEnded += HandleOnReturnButtonAnimationFinished;
        presentAnimationPlayer.AnimationFinished += HandleOnAnimationFinished;
        
        SetArtworkInformation("Jem");
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        returnBtn.OnButtonAnimationEnded -= HandleOnReturnButtonAnimationFinished;
        presentAnimationPlayer.AnimationFinished -= HandleOnAnimationFinished;
        OnReadyToClose = null;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Sets the artwork information associated with the provided key.
    /// If the key is invalid, no artwork information will be set.
    /// </summary>
    /// <param name="key">The key associated with the artwork information</param>
    public void SetArtworkInformation(string key)
    {
        ArtworkData data = ArtworkStatics.GetArtworkData(key);

        if (data == null) return;

        artTexture.Texture = data.ArtWorkTexture;
        commissionerName.Text = CommissionerSuffix + data.CommissionerName;
        artistName.Text = ArtistSuffix + data.ArtistName;

    } // end method

    /// <summary>
    /// Handles the loading of the artwork display.
    /// </summary>
    public void LoadArtworkDisplay()
    {
        presentAnimationPlayer.Stop();
        artworkAnimationPlayer.Stop();
        presentAnimationPlayer.Play(AnimationStatics.CLOSE_GIFT);
        AudioModule.Instance.PlayNotifyChannelTwo("res://Assets/Audio/BX_Open_Start.wav");
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS
    
    /// <summary>
    /// Handler for when the OnAnimationFinished event if fired from the animated texture button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReturnButtonAnimationFinished(object sender, EventArgs args)
    {
        OnReadyToClose?.Invoke(this, EventArgs.Empty);
        
    } // end method
    
    /// <summary>
    /// Handles the OnAnimationFinished event sent by the animation player. This is meant to chain
    /// animations together.
    /// </summary>
    /// <param name="animationName">The name of the previous animation</param>
    private void HandleOnAnimationFinished(StringName animationName)
    {
        if (!animationName.Equals(AnimationStatics.CLOSE_GIFT)) return;

        presentAnimationPlayer.Play(AnimationStatics.OPEN_GIFT);
        artworkAnimationPlayer.Play(AnimationStatics.FADE_IN);
        AudioModule.Instance.PlayNotifyChannelTwo("res://Assets/Audio/BX_Open_Final.wav", true);
        
    } // end method
    
    #endregion

} // end method