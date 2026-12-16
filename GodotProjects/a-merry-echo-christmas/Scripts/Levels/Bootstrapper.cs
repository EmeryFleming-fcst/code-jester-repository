using System;
using Chimera.Animations;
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
        InitializeBackgroundScene();
        InitializeMainMenuScene();
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        UninitializeBackgroundScene();
        UninitializeMainLevelScene();
        UninitializeMainMenuScene();
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Saves the game values.
    /// </summary>
    /// <param name="save">The values to be saved</param>
    public void SaveGame(SerializedSave save)
    {
        saveData = save;
        
        settings.SetValue("audio", "master_volume", save.MasterVolume);
        settings.SetValue("audio", "music_volume", save.MusicVolume);
        settings.SetValue("audio", "sfx_volume", save.SfxVolume);
        settings.SetValue("graphic", "resolution", save.Resolution.ToString());
        settings.SetValue("graphic", "window_type", save.WindowMode.ToString());
        settings.SetValue("save", "gallery_unlocked", save.IsGalleryUnlocked);
        settings.Save(saveDataPath);

    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Initializes the main level scene.
    /// </summary>
    private void InitializeMainLevelScene()
    {
        ulong start = Time.GetTicksUsec();
        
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
        sceneNode.AddChild(mainMenu);
        
    } // end method
    
    /// <summary>
    /// Uninitializes the main level scene.
    /// </summary>
    private void UninitializeMainLevelScene()
    {
        mainLevel.OnReadyToReturnToMainMenu -= HandleOnReadyToReturnToMainMenu;
        mainLevel?.QueueFree();
        mainLevel = null;
        
    } // end method
    
    /// <summary>
    /// Uninitializes the main menu scene.
    /// </summary>
    private void UninitializeMainMenuScene()
    {
        mainMenu.OnStartGameBtnPressed -= HandleOnStartGameBtnPressed;
        mainMenu.OnReadyToCloseGame -= HandleOnReadyToCloseGamePressed;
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
    /// Handlers for the OnReadyToReturnToMainMenu event fired by the LevelLoader.
    /// </summary>
    /// <param name="sender">The object that signaled the event</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReadyToReturnToMainMenu(object sender, EventArgs args)
    {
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
    /// Loads the save data for the game. 
    /// </summary>
    private void TryLoadSaveData()
    {
        settings = new ConfigFile();
        Error error = settings.Load(saveDataPath);

        if (error != Error.Ok)
        {
            // Load Default settings in.
            saveData = SerializedSave.Default;
            SaveGame(saveData);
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
        IsGalleryAvailable = saveData.IsGalleryUnlocked;
        
        // Volume
        int masterBusIndex = AudioServer.GetBusIndex("Master");
        int musicBusIndex = AudioServer.GetBusIndex("Music");
        int sfxBusIndex = AudioServer.GetBusIndex("SFX");
        AudioServer.SetBusVolumeDb(masterBusIndex, saveData.MasterVolume);
        AudioServer.SetBusVolumeDb(musicBusIndex, saveData.MusicVolume);
        AudioServer.SetBusVolumeDb(sfxBusIndex, saveData.SfxVolume);
        
        // Windowed information
        
        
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
        EWindowMode windowMode = Enum.Parse<EWindowMode>((string)settings.GetValue("graphic", "window_type"));
        EWindowResolution windowResolution = Enum.Parse<EWindowResolution>((string)settings.GetValue("graphic", "resolution"));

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
    
    #endregion
    
} // end class