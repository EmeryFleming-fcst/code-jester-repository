using System;
using Chimera.Components;
using Chimera.Enums;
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
    
    #endregion
    
    #region EXPORT VARIABLES

    [ExportGroup("Main Menu Buttons")]
    [Export] private CAnimatedTextureButton startGameBtn;
    [Export] private CAnimatedTextureButton galleryBtn;
    [Export] private CAnimatedTextureButton settingsBtn;
    [Export] private CAnimatedTextureButton exitGameBtn;

    [ExportGroup("Menus")] 
    [Export] private MarginContainer mainMenu;
    [Export] private CanvasLayer settingsMenu;
    [Export] private PauseMenu pauseMenu;
    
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
        
        startGameBtn.GrabFocus();
        
        base._Ready();
        
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        startGameBtn.OnButtonAnimationEnded -= HandleOnStartGameBtnPressed;
        galleryBtn.OnButtonAnimationEnded -= HandleOnGalleryBtnPressed;
        settingsBtn.OnButtonAnimationEnded -= HandleOnSettingsBtnPressed;
        exitGameBtn.OnButtonAnimationEnded -= HandleOnExitGameBtnPressed;
        pauseMenu.OnYesPressed -= HandleOnReadyToCloseGame;
        pauseMenu.OnNoPressed -= HandleOnPauseMenuNoPressed;
        
        OnStartGameBtnPressed = null;
        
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
        // TODO: Gallery Menu
        
    } // end method
    
    /// <summary>
    /// The Handler for the OnAnimationFinished event passed by the settings button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnSettingsBtnPressed(object sender, EventArgs args)
    {
        mainMenu.SetVisible(false);
        settingsMenu.SetVisible(true);
        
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
            
        }
        else if (settingsMenu.Visible)
        {
            // In the settings menu.
            // TODO: Save the settings using BootLoader.
            settingsMenu.SetVisible(false);
            mainMenu.SetVisible(true);
            
        }
        else
        {
            // In the pause menu.
            pauseMenu.SetVisible(false);
            mainMenu.SetVisible(true);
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
    /// Handlers for the OnNo event being fired from the pause menu.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnPauseMenuNoPressed(object sender, EventArgs args)
    {
        pauseMenu.SetVisible(false);
        mainMenu.SetVisible(true);
        
    } // end method
    
    #endregion

} // end class