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
    #region EXPORT VARIABLES

    [ExportGroup("Menu Buttons")]
    [Export] private Button startGameBtn;
    [Export] private Button galleryBtn;
    [Export] private Button settingsBtn;
    [Export] private Button exitGameBtn;

    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        startGameBtn.Pressed += HandleOnStartGameBtnPressed;
        galleryBtn.Pressed += HandleOnGalleryBtnPressed;
        settingsBtn.Pressed += HandleOnSettingsBtnPressed;
        exitGameBtn.Pressed += HandleOnExitGameBtnPressed;
        
        startGameBtn.GrabFocus();
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        startGameBtn.Pressed -= HandleOnStartGameBtnPressed;
        galleryBtn.Pressed -= HandleOnGalleryBtnPressed;
        settingsBtn.Pressed -= HandleOnSettingsBtnPressed;
        exitGameBtn.Pressed -= HandleOnExitGameBtnPressed;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Handler for the StartGameBtn pressed event.
    /// </summary>
    private void HandleOnStartGameBtnPressed()
    {
        
    } // end method

    /// <summary>
    /// Handler for the GalleryBtn pressed event.
    /// </summary>
    private void HandleOnGalleryBtnPressed()
    {
        
    } // end method

    /// <summary>
    /// Handler for the SettingsBtn pressed event.
    /// </summary>
    private void HandleOnSettingsBtnPressed()
    {
        
    } // end method

    /// <summary>
    /// Handler for the ExitGameBtn pressed event.
    /// </summary>
    private void HandleOnExitGameBtnPressed()
    {
        GetTree().Quit();
        
    } // end method
    
    #endregion

} // end class