using Godot;
using System;
using Chimera.Components;
using Chimera.Statics;
using Chimera.Utilities;

/// <summary>
/// A class used in a gallery menu.
/// </summary>
public partial class GalleryMenu : CanvasLayer
{
    #region EVENTS

    public event EventHandler OnReadyToReturnToMainMenu;
    
    #endregion
    
    #region CONSTANT VARIABLES
    
    private const string COMMISSIONER_PREFIX = "Commissioner: ";
    private const string ARTIST_PREFIX = "Artist: ";
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private CStaticTextureButton[] galleryButtons;
    [Export] private TextureRect galleryImage;
    [Export] private CAnimatedTextureButton returnButton;
    [Export] private Label commissionerLabel;
    [Export] private Label artistLabel;

    #endregion
    
    #region PRIVATE VARIABLES

    private string activeKey;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        returnButton.OnButtonAnimationEnded += HandleOnReturnButtonAnimationFinished;

        foreach (CStaticTextureButton button in galleryButtons)
        {
            button.OnButtonPressed += HandleOnGalleryButtonPressed;
        }
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        returnButton.OnButtonAnimationEnded -= HandleOnReturnButtonAnimationFinished;

        foreach (CStaticTextureButton button in galleryButtons)
        {
            button.OnButtonPressed -= HandleOnGalleryButtonPressed;
        }

        OnReadyToReturnToMainMenu = null;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Loads the gallery menu.
    /// </summary>
    public void LoadGalleryMenu()
    {
        activeKey = galleryButtons[0].GiftTag;
        LoadGalleryImageData(activeKey);
        SetVisible(true);
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Handler for the OnButtonPressed event fired by the Static Texture Button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="key">The key passed by the sender</param>
    private void HandleOnGalleryButtonPressed(object sender, string key)
    {
        if (activeKey == key) return;
        
        LoadGalleryImageData(key);
        
    } // end method
 
    /// <summary>
    /// Handler for the OnButtonAnimationFinished event fired by the Animated Texture Button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReturnButtonAnimationFinished(object sender, EventArgs args)
    {
        OnReadyToReturnToMainMenu?.Invoke(this, EventArgs.Empty);
        
    } // end method

    /// <summary>
    /// Loads the gallery image data for the specified key.
    /// </summary>
    /// <param name="key">The key associated with the gallery data</param>
    private void LoadGalleryImageData(string key)
    {
        ArtworkData newData = ArtworkStatics.GetArtworkData(key);

        if (newData == null) return;
        
        activeKey = key;
        galleryImage.Texture = newData.ArtWorkTexture;
        commissionerLabel.Text = COMMISSIONER_PREFIX + newData.CommissionerName;
        artistLabel.Text = ARTIST_PREFIX + newData.ArtistName;

    } // end method
    
    #endregion

} // end class