using Godot;
using System;
using Chimera.Components;
using Chimera.Modules;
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
    [Export] private Control closeUpMenu;
    [Export] private TextureRect closeUpGalleryImage;

    #endregion
    
    #region PROPERTIES

    public bool IsCloseUpMenuEnabled { get; private set; }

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

        // Add mouse signals to the image.
        galleryImage.MouseFilter = Control.MouseFilterEnum.Stop;
        galleryImage.GuiInput += HandleOnGalleryImageMouseInput;
        closeUpMenu.SetVisible(false);
        
        // Add mouse signal to the panel.
        closeUpGalleryImage.MouseFilter = Control.MouseFilterEnum.Stop;
        closeUpGalleryImage.GuiInput += HandleOnGalleryImageMouseInput;
        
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
        galleryImage.GuiInput -= HandleOnGalleryImageMouseInput;
        closeUpGalleryImage.GuiInput -= HandleOnGalleryImageMouseInput;
        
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
        IsCloseUpMenuEnabled = false;
        
    } // end method

    /// <summary>
    /// Exits the gallery menu.
    /// </summary>
    public void ExitGalleryMenu()
    {
        SetVisible(false);
        
    } // end method

    /// <summary>
    /// Exits the gallery menu popup.
    /// </summary>
    public void ExitGalleryMenuPopup()
    {
        IsCloseUpMenuEnabled = false;
        closeUpMenu.SetVisible(false);
        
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

    /// <summary>
    /// Handler for a mouse input event fired by the texture rect.
    /// </summary>
    /// <param name="event">The type of event that was fired</param>
    private void HandleOnGalleryImageMouseInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseButton)
        {
            // Ensure the left mouse button was pressed.
            if (mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed)
            {
                if (!IsCloseUpMenuEnabled)
                {
                    IsCloseUpMenuEnabled = true;
                    closeUpGalleryImage.Texture = galleryImage.Texture;
                    closeUpMenu.SetVisible(true);
                    AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Open.wav");
                }
                else
                {
                    IsCloseUpMenuEnabled = false;
                    closeUpMenu.SetVisible(false);
                    AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Close.wav");
                }
            }
        }
        
    } // end method
    
    #endregion

} // end class