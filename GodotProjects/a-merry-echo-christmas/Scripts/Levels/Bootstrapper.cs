using System;
using Chimera.Animations;
using Chimera.Modules;
using Chimera.Statics;
using Chimera.UI;
using Chimera.Utilities;
using Godot;

/// <summary>
/// A Bootstrapper class for Echo's Christmas Project. This should be the first script loaded by the game
/// and should stay alive throughout it's entire life cycle.
/// </summary>
public partial class Bootstrapper : Node
{
    #region CONSTANT VARIABLES

    private string saveDataPath = OS.GetExecutablePath().GetBaseDir().PathJoin("settings.cfg");

    private static readonly string[] PreloadedAudio = [
        "res://Assets/Audio/Ambience.wav",
        "res://Assets/Audio/Chasing_Cackler.mp3",
        "res://Assets/Audio/Footsteps.wav"
    ];

    #endregion
    
    #region EXPORT VARIABLES
    
    [ExportCategory("Packed Scenes")]
    [Export] private PackedScene mainMenuScene;
    [Export] private PackedScene mainLevelScene;
    [Export] private PackedScene backgroundScene;

    [ExportCategory("Nodes")] 
    [Export] private Node sceneNode;
    [Export] private Node backgroundParentNode;

    #endregion
    
    #region PROPERTIES

    public bool IsGalleryAvailable { get; set; }

    #endregion
    
    #region PRIVATE VARIABLES

    private CAnimatorComponent backgroundAnimatorComponent;
    private LevelLoader mainLevel;
    private MainMenu mainMenu;
    private ConfigFile settings;
    private SerializedSave saveData;
    
    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        ArtworkStatics.PrewarmArtworkStatics();
        TryLoadSaveData();
        InitializeBackgroundScene();
        InitializeMainMenuScene();
        InitializeAudioModule();
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        SaveGame(saveData);
        UninitializeBackgroundScene();
        UninitializeMainLevelScene();
        UninitializeMainMenuScene();
        UninitializeAudioModule();
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Initializes the main level scene.
    /// </summary>
    private void InitializeMainLevelScene()
    {
        Node node = mainLevelScene.Instantiate();
        mainLevel = (LevelLoader)node;
        mainLevel.OnReadyToReturnToMainMenu += HandleOnReadyToReturnToMainMenu;
        sceneNode.AddChild(mainLevel);

    } // end method

    /// <summary>
    /// Initializes the main menu scene.
    /// </summary>
    private void InitializeMainMenuScene()
    {
        Node node = mainMenuScene.Instantiate();
        mainMenu = (MainMenu)node;
        mainMenu.OnStartGameBtnPressed += HandleOnStartGameBtnPressed;
        mainMenu.OnReadyToCloseGame += HandleOnReadyToCloseGamePressed;
        mainMenu.OnSettingsMenuClosed += HandleOnSettingsMenuClosed;
        mainMenu.OnReadyToOpenSettings += HandleOnReadyToOpenSettings;
        mainMenu.LoadMainMenu(IsGalleryAvailable);
        sceneNode.AddChild(mainMenu);
        
    } // end method
    
    /// <summary>
    /// Uninitializes the main level scene.
    /// </summary>
    private void UninitializeMainLevelScene()
    {
        if (mainLevel == null) return;
        
        mainLevel.OnReadyToReturnToMainMenu -= HandleOnReadyToReturnToMainMenu;
        mainLevel?.QueueFree();
        mainLevel = null;
        
    } // end method
    
    /// <summary>
    /// Uninitializes the main menu scene.
    /// </summary>
    private void UninitializeMainMenuScene()
    {
        if (mainMenu == null) return;
        
        mainMenu.OnStartGameBtnPressed -= HandleOnStartGameBtnPressed;
        mainMenu.OnReadyToCloseGame -= HandleOnReadyToCloseGamePressed;
        mainMenu.OnSettingsMenuClosed -= HandleOnSettingsMenuClosed;
        mainMenu.OnReadyToOpenSettings -= HandleOnReadyToOpenSettings;
        mainMenu?.QueueFree();
        mainMenu = null;
        
    } // end method

    /// <summary>
    /// Initializes the background scene.
    /// </summary>
    private void InitializeBackgroundScene()
    {
        // Instantiate the node.
        Node node = backgroundScene.Instantiate();
        
        // Get a stored reference to it.
        backgroundAnimatorComponent = node as CAnimatorComponent;
        
        // Add it to the scene.
        backgroundParentNode.AddChild(node);
        backgroundAnimatorComponent?.PlayAnimation();
        
    } // end method

    /// <summary>
    /// Uninitializes the background scene.
    /// </summary>
    private void UninitializeBackgroundScene()
    {
        backgroundAnimatorComponent?.StopAnimation();
        backgroundAnimatorComponent?.QueueFree();
        backgroundAnimatorComponent = null;
        
    } // end method

    /// <summary>
    /// Initializes the audio module.
    /// </summary>
    private void InitializeAudioModule()
    {
        AudioModule.Instance.PreloadAudioStreams(PreloadedAudio);
        AudioModule.Instance.PlayAmbienceChannel(true, 3.0f);
        
    } // end method

    /// <summary>
    /// Uninitializes the audio module.
    /// </summary>
    private void UninitializeAudioModule()
    {
        AudioModule.Instance.FlushAllCachedAudioStreams();
        
    } // end method

    /// <summary>
    /// Handlers for the OnReadyToReturnToMainMenu event fired by the LevelLoader.
    /// </summary>
    /// <param name="sender">The object that signaled the event</param>
    /// <param name="victoryAchieved">True if the victory condition was met</param>
    private void HandleOnReadyToReturnToMainMenu(object sender, bool victoryAchieved)
    {
        // Prevent overriding the gallery unlock.
        if (!IsGalleryAvailable)
        {
            IsGalleryAvailable = victoryAchieved;
            SaveGame(saveData);
        }
        
        UninitializeMainLevelScene();
        InitializeMainMenuScene();
        GetTree().Paused = false;
        
    } // end method
    
    /// <summary>
    /// Handler for the On Start Game Button Pressed event fired by the main menu.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnStartGameBtnPressed(object sender, EventArgs args)
    {
        UninitializeMainMenuScene();
        InitializeMainLevelScene();
        
    } // end method

    /// <summary>
    /// Handler for the OnReadyToCloseGame event fired from the main menu.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReadyToCloseGamePressed(object sender, EventArgs args)
    {
        GetTree().Quit();
        
    } // end method

    /// <summary>
    /// Handler for the OnSettingsMenuClosed event fired from the main menu.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnSettingsMenuClosed(object sender, SerializedSaveEventArgs args)
    {
        SaveGame(args.SaveData);
        
    } // end method

    /// <summary>
    /// Handler for the OnReadyToOpenSettings event fired from the main menu.
    /// </summary>
    /// <param name="sender">The object that fired the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReadyToOpenSettings(object sender, EventArgs args)
    {
        mainMenu.LoadSettingsMenu(saveData);
        
    } // end method

    /// <summary>
    /// Loads the save data for the game. 
    /// </summary>
    private void TryLoadSaveData()
    {
        // Try to load the save.
        settings = new ConfigFile();
        Error error = settings.Load(saveDataPath);

        if (error != Error.Ok)
        {
            // Load Default settings in if loading failed.
            saveData = SerializedSave.Default;
            
            // Save the settings.
            SaveGame(saveData);
            
            // Apply the settings
            TryApplySettings(saveData);
        }
        else
        {
            // Load the settings
            TryLoadSettings();
        }
        
    } // end method
    
    /// <summary>
    /// Tries to apply the settings as necessary.
    /// </summary>
    /// <param name="data">The save data being applied</param>
    private void TryApplySettings(SerializedSave data)
    {
        // Gallery
        IsGalleryAvailable = data.IsGalleryUnlocked;
        
        // Volume
        int masterBusIndex = AudioServer.GetBusIndex("Master");
        int musicBusIndex = AudioServer.GetBusIndex("Music");
        int sfxBusIndex = AudioServer.GetBusIndex("SFX");
        AudioServer.SetBusVolumeDb(masterBusIndex, Mathf.LinearToDb(data.MasterVolume));
        AudioServer.SetBusVolumeDb(musicBusIndex, Mathf.LinearToDb(data.MusicVolume));
        AudioServer.SetBusVolumeDb(sfxBusIndex, Mathf.LinearToDb(data.SfxVolume));
        
        // Windowed information
        if (data.WindowMode == EWindowMode.Fullscreen)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
            Input.MouseMode = Input.MouseModeEnum.Confined;
        }
        else if (data.WindowMode == EWindowMode.Windowed)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
        else if (data.WindowMode == EWindowMode.Borderless)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
        
        // Resolution Information
        Vector2I newResolution = new(1920, 1080);
        
        // Use index values to decide resolution.
        if (data.Resolution == EWindowResolution.TwoFiveSixZero)
        {
            newResolution = new Vector2I(2560, 1440);
        }
        else if (data.Resolution == EWindowResolution.OneNineTwoZero)
        {
            newResolution = new Vector2I(1920, 1080);
        }
        else if (data.Resolution == EWindowResolution.OneTwoEightZero)
        {
            newResolution = new Vector2I(1280, 720);
        }
        else if (data.Resolution == EWindowResolution.SixFourZero)
        {
            newResolution = new Vector2I(640, 360);
        }
        
        DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        DisplayServer.WindowSetSize(newResolution);
        
        // Make sure screen is centered after being resized.
        int currentScreen = DisplayServer.WindowGetCurrentScreen();
        Vector2I screenPosition = DisplayServer.ScreenGetPosition(currentScreen);
        Vector2I screenSize = DisplayServer.ScreenGetSize(currentScreen);
        Vector2I centeredPosition = screenPosition + (screenSize - newResolution) / 2;
        DisplayServer.WindowSetPosition(centeredPosition);
        
        
    } // end method

    /// <summary>
    /// Attempts to load the settings into their values.
    /// </summary>
    private void TryLoadSettings()
    {
        bool isGalleryUnlocked = (bool) settings.GetValue("save", "gallery_unlocked", false);
        float masterVolume = (float) settings.GetValue("audio", "master_volume", 1.0f);
        float musicVolume = (float) settings.GetValue("audio", "music_volume", 0.75f);
        float sfxVolume = (float) settings.GetValue("audio", "sfx_volume", 0.75f);
        EWindowMode windowMode = 
            Enum.Parse<EWindowMode>((string)settings.GetValue("graphic", "window_type"));
        EWindowResolution windowResolution = 
            Enum.Parse<EWindowResolution>((string)settings.GetValue("graphic", "resolution"));

        saveData = new SerializedSave(
            isGalleryUnlocked,
            masterVolume,
            musicVolume,
            sfxVolume,
            windowMode,
            windowResolution
        );
        
        TryApplySettings(saveData);

    } // end method
    
    /// <summary>
    /// Saves the game values.
    /// </summary>
    /// <param name="save">The values to be saved</param>
    private void SaveGame(SerializedSave save)
    {
        saveData = save;
        
        settings.SetValue("audio", "master_volume", save.MasterVolume);
        settings.SetValue("audio", "music_volume", save.MusicVolume);
        settings.SetValue("audio", "sfx_volume", save.SfxVolume);
        settings.SetValue("graphic", "resolution", save.Resolution.ToString());
        settings.SetValue("graphic", "window_type", save.WindowMode.ToString());
        settings.SetValue("save", "gallery_unlocked", IsGalleryAvailable);
        settings.Save(saveDataPath);

    } // end method
    
    #endregion
    
    #region DEBUG METHODS

    /// <summary>
    /// A Debug statement to print out information about saved data.
    /// </summary>
    /// <param name="data">The data to be displayed</param>
    private void DebugSaveData(SerializedSave data)
    {
        GD.Print("Gallery Unlocked: ", data.IsGalleryUnlocked);
        GD.Print("Master Volume: ", data.MasterVolume);
        GD.Print("Music Volume: ", data.MusicVolume);
        GD.Print("SFX Volume: ", data.SfxVolume);
        GD.Print("Window Mode: ", data.WindowMode);
        GD.Print("Resolution: ", data.Resolution);
        
    } // end method
    
    #endregion
    
} // end class