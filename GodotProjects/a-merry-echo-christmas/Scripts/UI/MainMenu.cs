using System;
using Chimera.Components;
using Chimera.Enums;
using Chimera.Modules;
using Chimera.Utilities;
using Godot;
namespace Chimera.UI;

/// <summary>
/// A class for a main menu containing the following controls:
/// <list type="bullet">
///     <item>
///         <description>Start Game</description>
///     </item>
///     <item>
///         <description>Gallery</description>
///     </item>
///     <item>
///         <description>Settings</description>
///     </item>
///     <item>
///         <description>End Game</description>
///     </item>
/// </list>
/// </summary>
public partial class MainMenu : Control
{
    #region EVENTS
    
    public event EventHandler OnStartGameBtnPressed;
    public event EventHandler OnReadyToCloseGame;
    public event EventHandler<SerializedSaveEventArgs> OnSettingsMenuClosed;
    public event EventHandler OnReadyToOpenSettings;
    
    #endregion
    
    #region EXPORT VARIABLES

    [ExportGroup("Main Menu Buttons")]
    [Export] private CAnimatedTextureButton startGameBtn;
    [Export] private CAnimatedTextureButton galleryBtn;
    [Export] private CAnimatedTextureButton settingsBtn;
    [Export] private CAnimatedTextureButton exitGameBtn;

    [ExportGroup("Menus")] 
    [Export] private MarginContainer mainMenu;
    [Export] private SettingsMenu settingsMenu;
    [Export] private PauseMenu pauseMenu;
    [Export] private GalleryMenu galleryMenu;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        startGameBtn.OnButtonAnimationEnded += HandleOnStartGameBtnPressed;
        galleryBtn.OnButtonAnimationEnded += HandleOnGalleryBtnPressed;
        settingsBtn.OnButtonAnimationEnded += HandleOnSettingsBtnPressed;
        exitGameBtn.OnButtonAnimationEnded += HandleOnExitGameBtnPressed;
        pauseMenu.OnYesPressed += HandleOnReadyToCloseGame;
        pauseMenu.OnNoPressed += HandleOnPauseMenuNoPressed;
        settingsMenu.OnReadyToClose += HandleOnSettingsReadyToClose;
        galleryMenu.OnReadyToReturnToMainMenu += HandleOnGalleryReadyToReturnToMainMenu;
        
        startGameBtn.GrabFocus();
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        startGameBtn.OnButtonAnimationEnded -= HandleOnStartGameBtnPressed;
        galleryBtn.OnButtonAnimationEnded -= HandleOnGalleryBtnPressed;
        settingsBtn.OnButtonAnimationEnded -= HandleOnSettingsBtnPressed;
        exitGameBtn.OnButtonAnimationEnded -= HandleOnExitGameBtnPressed;
        pauseMenu.OnYesPressed -= HandleOnReadyToCloseGame;
        pauseMenu.OnNoPressed -= HandleOnPauseMenuNoPressed;
        settingsMenu.OnReadyToClose -= HandleOnSettingsReadyToClose;
        galleryMenu.OnReadyToReturnToMainMenu -= HandleOnGalleryReadyToReturnToMainMenu;
        
        OnStartGameBtnPressed = null;
        OnSettingsMenuClosed = null;
        OnReadyToOpenSettings = null;
        
        base._ExitTree();
        
    } // end method

    /// <inheritdoc/>
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(nameof(EInputType.Escape)))
        {
            HandleOnEscapePressed();
        }
        
        base._UnhandledInput(@event);
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Loads the main menu with necessary settings.
    /// </summary>
    /// <param name="isGalleryEnabled">True if the gallery is enabled</param>
    public void LoadMainMenu(bool isGalleryEnabled)
    {
        galleryBtn.Visible = isGalleryEnabled;
        
    } // end method

    /// <summary>
    /// Called to load the settings menu from the Bootstrapper.
    /// </summary>
    /// <param name="saveData">The save data to load the settings menu with</param>
    public void LoadSettingsMenu(SerializedSave saveData)
    {
        settingsMenu.LoadSettingData(saveData);
        mainMenu.SetVisible(false);
        settingsMenu.EnableSettingsMenu();
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS
    
    /// <summary>
    /// The Handler for the OnAnimationFinished event passed by the start button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnStartGameBtnPressed(object sender, EventArgs args)
    {
        OnStartGameBtnPressed?.Invoke(this, EventArgs.Empty);
        
    } // end method
    
    /// <summary>
    /// The Handler for the OnAnimationFinished event passed by the gallery button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnGalleryBtnPressed(object sender, EventArgs args)
    {
        mainMenu.SetVisible(false);
        galleryMenu.LoadGalleryMenu();
        
    } // end method
    
    /// <summary>
    /// The Handler for the OnAnimationFinished event passed by the settings button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnSettingsBtnPressed(object sender, EventArgs args)
    {
        mainMenu.SetVisible(false);
        OnReadyToOpenSettings?.Invoke(this, args);
        
    } // end method
    
    /// <summary>
    /// The Handler for the OnAnimationFinished event passed by the exit button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnExitGameBtnPressed(object sender, EventArgs args)
    {
        mainMenu.SetVisible(false);
        pauseMenu.SetVisible(true);
        
    } // end method

    /// <summary>
    /// Handler for the escape key being pressed.
    /// </summary>
    private void HandleOnEscapePressed()
    {
        // Do a context check.
        if (mainMenu.Visible)
        {
            pauseMenu.SetVisible(true);
            mainMenu.SetVisible(false);
            AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Open.wav");
        }
        else if (settingsMenu.Visible)
        {
            mainMenu.SetVisible(true);
            settingsMenu.SetVisible(false);
            AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Close.wav");
            
            // Intercept it to save
            SerializedSaveEventArgs args = new(settingsMenu.TryGetValueData());
            OnSettingsMenuClosed?.Invoke(this, args);
        }
        else if (galleryMenu.Visible)
        {
            if (galleryMenu.IsCloseUpMenuEnabled)
            {
                galleryMenu.ExitGalleryMenuPopup();
                AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Close.wav");
            }
            else
            {
                galleryMenu.SetVisible(false);
                mainMenu.SetVisible(true);
                AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Close.wav");
            }
        }
        else
        {
            // In the pause menu.
            pauseMenu.SetVisible(false);
            mainMenu.SetVisible(true);
            AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Close.wav");
        }
        
    } // end method

    /// <summary>
    /// Handler for the OnYes event being fired from the Pause menu.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReadyToCloseGame(object sender, EventArgs args)
    {
        OnReadyToCloseGame?.Invoke(this, EventArgs.Empty);

    } // end method

    /// <summary>
    /// Handler for the OnNo event being fired from the pause menu.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnPauseMenuNoPressed(object sender, EventArgs args)
    {
        pauseMenu.SetVisible(false);
        mainMenu.SetVisible(true);
        
    } // end method

    /// <summary>
    /// Handler for the OnSettingsReadyToClose event fired from settings.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnSettingsReadyToClose(object sender, SerializedSaveEventArgs args)
    {
        settingsMenu.SetVisible(false);
        mainMenu.SetVisible(true);
        OnSettingsMenuClosed?.Invoke(this, args);
        
    } // end method

    /// <summary>
    /// Handler for the OnReadyToReturnToMainMenu event fired from the gallery menu.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnGalleryReadyToReturnToMainMenu(object sender, EventArgs args)
    {
        galleryMenu.SetVisible(false);
        mainMenu.SetVisible(true);
        
    } // end method
    
    #endregion

} // end class