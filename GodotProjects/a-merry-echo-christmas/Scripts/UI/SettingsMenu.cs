using Godot;
using System;
using Chimera.Components;
using Chimera.Modules;
using Chimera.Statics;
using Chimera.UI;
using Chimera.Utilities;

/// <summary>
/// A class that represents the settings menu within a game.
/// </summary>
public partial class SettingsMenu : CanvasLayer
{
    #region EVENTS

    /// <summary>
    /// Fired when the menu is ready to closed.
    /// </summary>
    public event EventHandler<SerializedSaveEventArgs> OnReadyToClose;

    #endregion
    
    #region EXPORT VARIABLES

    [ExportGroup("Buttons")] 
    [Export] private CAnimatedTextureButton returnBtn;
    [Export] private Slider masterVolumeSlider;
    [Export] private Slider musicVolumeSlider;
    [Export] private Slider sfxVolumeSlider;
    [Export] private Button fullscreenButton;
    [Export] private Button windowedButton;
    [Export] private Button borderlessButton;
    [Export] private OptionButton resolutionOptionButton;
    
    #endregion
    
    #region PRIVATE VARIABLES

    private ButtonGroup windowModeGroup;
    private BaseButton activeWindowButton;
    private int masterBusIndex;
    private int musicBusIndex;
    private int sfxBusIndex;
    private bool isLoadingData;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        masterBusIndex = AudioServer.GetBusIndex(AudioStatics.MASTER_BUS);
        musicBusIndex = AudioServer.GetBusIndex(AudioStatics.MUSIC_BUS);
        sfxBusIndex = AudioServer.GetBusIndex(AudioStatics.SFX_BUS);
        
        returnBtn.OnButtonAnimationEnded += HandleOnReturnButtonAnimationFinished;
        masterVolumeSlider.ValueChanged += HandleOnMasterVolumeChanged;
        musicVolumeSlider.ValueChanged += HandleOnMusicVolumeChanged;
        sfxVolumeSlider.ValueChanged += HandleOnSfxVolumeChanged;
        resolutionOptionButton.ItemSelected += HandleOnResolutionOptionItemSelected;
        resolutionOptionButton.Pressed += HandleOnResolutionOptionPressed;

        windowModeGroup = fullscreenButton.GetButtonGroup();
        windowModeGroup.Pressed += HandleOnWindowModeButtonGroupPressed;
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        OnReadyToClose = null;
        returnBtn.OnButtonAnimationEnded -= HandleOnReturnButtonAnimationFinished;
        masterVolumeSlider.ValueChanged -= HandleOnMasterVolumeChanged;
        musicVolumeSlider.ValueChanged -= HandleOnMusicVolumeChanged;
        sfxVolumeSlider.ValueChanged -= HandleOnSfxVolumeChanged;
        windowModeGroup.Pressed -= HandleOnWindowModeButtonGroupPressed;
        resolutionOptionButton.ItemSelected -= HandleOnResolutionOptionItemSelected;
        resolutionOptionButton.Pressed -= HandleOnResolutionOptionPressed;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Loads the current data settings into the fields.
    /// </summary>
    /// <param name="data">The data to be loaded</param>
    /// <remarks>This should be called before enabling the menu</remarks>
    public void LoadSettingData(SerializedSave data)
    {
        // Block data changes from firing events.
        isLoadingData = true;
        
        // Disable the resolution scale button.
        resolutionOptionButton.SetDisabled(true);
        
        // Set the volume settings.
        masterVolumeSlider.SetValue(data.MasterVolume);
        musicVolumeSlider.SetValue(data.MusicVolume);
        sfxVolumeSlider.SetValue(data.SfxVolume);

        // Set the radio button settings.
        if (data.WindowMode == EWindowMode.Fullscreen)
        {
            fullscreenButton.SetPressed(true);
            activeWindowButton = fullscreenButton;
        }
        else if (data.WindowMode == EWindowMode.Windowed)
        {
            windowedButton.SetPressed(true);
            activeWindowButton = windowedButton;
            resolutionOptionButton.SetDisabled(false);
        }
        else if (data.WindowMode == EWindowMode.Borderless)
        {
            borderlessButton.SetPressed(true);
            activeWindowButton = borderlessButton;
        }
        
        // Option Button Settings
        if (data.Resolution == EWindowResolution.TwoFiveSixZero)
        {
            resolutionOptionButton.Select(0);
            
        }
        else if (data.Resolution == EWindowResolution.OneNineTwoZero)
        {
            resolutionOptionButton.Select(1);
        }
        else if (data.Resolution == EWindowResolution.OneTwoEightZero)
        {
            resolutionOptionButton.Select(2);
        }
        else if (data.Resolution == EWindowResolution.SixFourZero)
        {
            resolutionOptionButton.Select(3);
        }

    } // end method

    /// <summary>
    /// Enables the settings menu.
    /// </summary>
    public void EnableSettingsMenu()
    {
        isLoadingData = false;
        SetVisible(true);
        
    } // end method

    /// <summary>
    /// Tries to get the values from the settings.
    /// </summary>
    /// <returns>A struct containing the settings data</returns>
    public SerializedSave TryGetValueData()
    {
        return LoadMenuValues();

    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Handler for the OnAnimationFinished event fired from the return button.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReturnButtonAnimationFinished(object sender, EventArgs args)
    {
        SerializedSave newSave = LoadMenuValues();
        SerializedSaveEventArgs newArgs = new(newSave);
        
        OnReadyToClose?.Invoke(this, newArgs);

    } // end method
    
    /// <summary>
    /// Handler for the OnValueChanged event fired from the master volume slider.
    /// </summary>
    /// <param name="value">The new value of the slider</param>
    private void HandleOnMasterVolumeChanged(double value)
    {
        if (isLoadingData) return;
        
        AudioServer.SetBusVolumeDb(masterBusIndex, Mathf.LinearToDb((float)value));
        AudioModule.Instance.PlayButtonTickChannel();
        
    } // end method
    
    /// <summary>
    /// Handler for the OnValueChanged event fired from the music volume slider.
    /// </summary>
    /// <param name="value">The new value of the slider</param>
    private void HandleOnMusicVolumeChanged(double value)
    {
        if (isLoadingData) return;
        
        AudioServer.SetBusVolumeDb(musicBusIndex, Mathf.LinearToDb((float)value));
        AudioModule.Instance.PlayButtonTickChannel();
        
        
    } // end method
    
    /// <summary>
    /// Handler for the OnValueChanged event fired from the sfx volume slider.
    /// </summary>
    /// <param name="value">The new value of the slider</param>
    private void HandleOnSfxVolumeChanged(double value)
    {
        if (isLoadingData) return;
        
        AudioServer.SetBusVolumeDb(sfxBusIndex, Mathf.LinearToDb((float)value));
        AudioModule.Instance.PlayButtonTickChannel();
        
    } // end method

    /// <summary>
    /// Handler for the Pressed event fired from the button group.
    /// </summary>
    /// <param name="button">The button that was pressed</param>
    private void HandleOnWindowModeButtonGroupPressed(BaseButton button)
    {
        if (isLoadingData) return;
        
        // Stop duplicate presses.
        if (button.ButtonPressed && button == activeWindowButton) return;
        AudioModule.Instance.PlayButtonClickChannel("res://Assets/Audio/UI_Btn_Click.wav");
        
        if (button == fullscreenButton)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
            Input.MouseMode = Input.MouseModeEnum.Confined;
            resolutionOptionButton.SetDisabled(true);
        }
        else if (button == windowedButton)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
            Input.MouseMode = Input.MouseModeEnum.Visible;
            resolutionOptionButton.SetDisabled(false);
            
        }
        else if (button == borderlessButton)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            Input.MouseMode = Input.MouseModeEnum.Visible;
            resolutionOptionButton.SetDisabled(true);
        }

        activeWindowButton = button;

    } // end method

    /// <summary>
    /// Handler for the ItemSelected event fired from the resolution option button.
    /// </summary>
    /// <param name="index">The index of the item selected</param>
    private void HandleOnResolutionOptionItemSelected(long index)
    {
        if (isLoadingData) return;
        AudioModule.Instance.PlayButtonClickChannel("res://Assets/Audio/UI_Btn_Click.wav");
        
        Vector2I newResolution = new(1920, 1080);
        
        // Use index values to decide resolution.
        if (index == 0)
        {
            newResolution = new Vector2I(2560, 1440);
        }
        else if (index == 1)
        {
            newResolution = new Vector2I(1920, 1080);
        }
        else if (index == 2)
        {
            newResolution = new Vector2I(1280, 720);
        }
        else if (index == 3)
        {
            newResolution = new Vector2I(640, 360);
        }
        
        DisplayServer.WindowSetSize(newResolution);
        
        // Make sure screen is centered after being resized.
        int currentScreen = DisplayServer.WindowGetCurrentScreen();
        Vector2I screenPosition = DisplayServer.ScreenGetPosition(currentScreen);
        Vector2I screenSize = DisplayServer.ScreenGetSize(currentScreen);
        Vector2I centeredPosition = screenPosition + (screenSize - newResolution) / 2;
        DisplayServer.WindowSetPosition(centeredPosition);

    } // end method

    /// <summary>
    /// Loads the values from the various buttons into a save.
    /// </summary>
    /// <returns>A save holding the values</returns>
    private SerializedSave LoadMenuValues()
    {
        float masterVolume = (float)masterVolumeSlider.GetValue();
        float musicVolume = (float)musicVolumeSlider.GetValue();
        float sfxVolume = (float)sfxVolumeSlider.GetValue();
        EWindowMode windowMode = EWindowMode.Windowed;
        BaseButton button = windowModeGroup.GetPressedButton();

        if (button != null)
        {
            if (button.Name == "FullscreenRadioButton")
            {
                windowMode = EWindowMode.Fullscreen;
            }
            else if (button.Name == "WindowedRadioButton")
            {
                windowMode = EWindowMode.Windowed;
            }
            else if (button.Name == "BorderlessWindowedRadioButton")
            {
                windowMode = EWindowMode.Borderless;
            }
        }
        else
        {
            windowMode = EWindowMode.Windowed;
        }

        int radioIndex = resolutionOptionButton.GetSelected();
        EWindowResolution resolution = EWindowResolution.OneNineTwoZero;

        if (radioIndex == 0)
        {
            resolution = EWindowResolution.TwoFiveSixZero;
        }
        else if (radioIndex == 1)
        {
            resolution = EWindowResolution.OneNineTwoZero;
        }
        else if (radioIndex == 2)
        {
            resolution = EWindowResolution.OneTwoEightZero;
        }
        else if (radioIndex == 3)
        {
            resolution = EWindowResolution.SixFourZero;
        }

        return new SerializedSave(false, masterVolume, musicVolume, sfxVolume, windowMode, resolution);
        
    } // end method
    
    /// <summary>
    /// Handler for the Pressed event fired by the option button.
    /// </summary>
    private void HandleOnResolutionOptionPressed()
    {
        AudioModule.Instance.PlayButtonClickChannel("res://Assets/Audio/UI_Btn_Click.wav");
    }
    // end method

    #endregion

} // end class