using System;
using Chimera.Actors;
using Godot;
using Chimera.Animations;
using Chimera.Controllers;
using Chimera.Enums;
using Chimera.Modules;
using Chimera.Modules.Input;
using Chimera.Modules.Pooling;
using Chimera.Modules.Processing;
using Chimera.Modules.Spawning;
using Chimera.UI;

/// <summary>
/// The glue class for the MainLevel of AMerryEchoChristmas.
/// </summary>
public partial class LevelLoader : Node
{
    #region PACKED SCENES
    
    private static readonly string[] EnemyActors =
    [
        "res://Scenes/Actors/NPCs/cheetah.tscn",
        "res://Scenes/Actors/NPCs/cixia.tscn",
        "res://Scenes/Actors/NPCs/doom.tscn",
        "res://Scenes/Actors/NPCs/hunter.tscn",
        "res://Scenes/Actors/NPCs/jem.tscn",
        "res://Scenes/Actors/NPCs/nushi.tscn",
        "res://Scenes/Actors/NPCs/orange.tscn",
        "res://Scenes/Actors/NPCs/perpetual.tscn",
        "res://Scenes/Actors/NPCs/lyu.tscn",
        "res://Scenes/Actors/NPCs/ryzen.tscn",
        "res://Scenes/Actors/NPCs/ace.tscn",
        "res://Scenes/Actors/NPCs/gilcongane.tscn",
        "res://Scenes/Actors/NPCs/promi_sing.tscn",
        "res://Scenes/Actors/NPCs/konzu.tscn",
        "res://Scenes/Actors/NPCs/aeon.tscn",
        "res://Scenes/Actors/NPCs/nailwind.tscn",
        "res://Scenes/Actors/NPCs/map.tscn",
        "res://Scenes/Actors/NPCs/pallyden.tscn",
        "res://Scenes/Actors/NPCs/sui.tscn",
        "res://Scenes/Actors/NPCs/dennis.tscn"
    ];
    
    #endregion
    
    #region EVENTS

    public event EventHandler<bool> OnReadyToReturnToMainMenu;
    
    #endregion
    
    #region EXPORT VARIABLES
    
    [ExportCategory("Data")]
    [Export] private Node2D backgroundParentNode;
    [Export] private float actorSpawnDelay;
    [Export] private int spawnerCount;
    [Export] private int backRowZIndex;
    [Export] private int frontRowZIndex;
    [Export] private float movementSpeed;
    [Export] private float movementSpeedBackRow;

    [ExportCategory("Scene Modules")] 
    [Export] private MInputModule inputModule;
    [Export] private MProcessingModule playerProcessingModule;
    [Export] private MProcessingModule enemyProcessingModule;
    [Export] private MActorSpawningModule rightActorSpawningModule;
    [Export] private MActorSpawningModule leftActorSpawningModule;
    [Export] private CharacterController characterController;
    [Export] private TrackerController trackerController;

    [ExportCategory("UI Nodes")] 
    [Export] private PauseMenu pauseMenu;
    [Export] private ArtMenu artMenu;
    [Export] private VictoryMenu victoryMenu;

    #endregion
    
    #region PRIVATE VARIABLES

    private CAnimatorComponent backgroundAnimatorComponent;
    private float halfWayPointOfScreen;
    private bool isInArtMenu;
    private bool isVictory;
    
    #endregion
    
    #region GODOT METHODS

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override async void _Ready()
    {
        halfWayPointOfScreen = GetViewport().GetVisibleRect().Size.Y;
        halfWayPointOfScreen -= halfWayPointOfScreen / 4;
        pauseMenu.SetVisible(false);
        
        // Initialize menus.
        InitializePauseMenu();
        InitializeArtMenu();
        InitializeVictoryMenu();
        
        // Initialize the different controllers.
        InitializeCharacterController();
        InitializeTrackerController();
        InitializeUniversalInputs();
        InitializeEnemySpawners();
        
        // Enable Player Controls.
        EnableInputModuleProcessing();
        EnablePlayerProcessor();
        
        // Enable Subwoofer spawning.
        EnableEnemyProcessor();
        
        ToggleMouseCursor(false);
        
        // Short delay.
        await ToSignal(GetTree().CreateTimer(actorSpawnDelay), "timeout");
        
        AudioModule.Instance.PlayAmbienceChannelTwo(true, 5.0f);
        AudioModule.Instance.PlayMusicChannel(true, 1.0f);
        AudioModule.Instance.PlayNotifyChannel("res://Assets/Audio/Game_Start.wav");

    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        DisableInputModuleProcessing();
        DisableEnemyProcessor();
        DisablePlayerProcessor();
        
        UninitializePauseMenu();
        UninitializeArtMenu();
        UninitializeVictoryMenu();
        UninitializeTrackerController();
        UninitializeCharacterController();
        UninitializeUniversalInputs();
        UninitializeEnemySpawners();
        
        AudioModule.Instance.PlayAmbienceChannelTwo(false);
        AudioModule.Instance.PlayMusicChannel(false, 1.0f);
        AudioModule.Instance.StopNotifyChannel();
        AudioModule.Instance.StopNotifyChannelTwo();
        
        base._ExitTree();
        
    } // end method
    
    #endregion
    
    #region PRIVATE METHODS
    
    #region INITIALIZER METHODS
    
    /// <summary>
    /// Initializes the character controller. Sets up the bindings and enables it.
    /// </summary>
    private void InitializeCharacterController()
    {
        characterController.Initialize(trackerController);
        SetupCharacterControllerInputBindings();
        characterController.EnableController();
        playerProcessingModule.RegisterFragment(characterController, EProcessingFragmentType.Physics);
        characterController.OnEnemyCaptured += HandleOnEnemyCaptured;

    } // end method
    
    /// <summary>
    /// Initializes the tracking controller. Binds to the OnTrackTargetCompleted event.
    /// Subscribes to the Jump input event.
    /// </summary>
    private void InitializeTrackerController()
    {
        trackerController.Initialize(characterController);
        trackerController.OnTrackToTargetCompleted += HandleTrackerOnTrackToTargetCompleted;
        inputModule.SubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed,
            trackerController.TrackToTargetWithEvent);
        playerProcessingModule.RegisterFragment(trackerController, EProcessingFragmentType.Physics);

    } // end method
    
    /// <summary>
    /// Binds to the jump and Escape inputs.
    /// </summary>
    private void InitializeUniversalInputs()
    {
        inputModule.SubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed, HandleOnJumpPressed);
        inputModule.SubscribeToInputEvent(EInputType.Escape, EInputExecutionType.InputPressed, HandleOnEscapePressed);

    } // end method
    
    /// <summary>
    /// Initializes the enemy spawners. Randomizes the list of EnemyActors, splits them in two, and gives each half
    /// to one of the two spawners.
    /// </summary>
    private void InitializeEnemySpawners()
    {
        Random.Shared.Shuffle(EnemyActors);
        int midPoint = EnemyActors.Length / 2;
        string[] firstHalf = EnemyActors[..midPoint];
        string[] secondHalf = EnemyActors[midPoint..];
        
        leftActorSpawningModule.Initialize(
            PSpawningModuleParams.IndefinitePooled,
            0.0f, 
            actorSpawnDelay,
            firstHalf, 
            Vector2.Left);
        leftActorSpawningModule.FragmentReadyToSpawn += HandleOnFragmentReadyToSpawnLeft;
        leftActorSpawningModule.SpawningCompleted += HandleOnSpawningCompleted;
        enemyProcessingModule.RegisterFragment(leftActorSpawningModule, EProcessingFragmentType.Physics);
        
        rightActorSpawningModule.Initialize(
            PSpawningModuleParams.IndefinitePooled,
            0.0f, 
            actorSpawnDelay,
            secondHalf, 
            Vector2.Right);
        rightActorSpawningModule.FragmentReadyToSpawn += HandleOnFragmentReadyToSpawnRight;
        rightActorSpawningModule.SpawningCompleted += HandleOnSpawningCompleted;
        enemyProcessingModule.RegisterFragment(rightActorSpawningModule, EProcessingFragmentType.Physics);

    } // end method

    /// <summary>
    /// Initializes the pause menu. Subscribes to the events.
    /// </summary>
    private void InitializePauseMenu()
    {
        pauseMenu.OnYesPressed += HandleOnPauseMenuYesPressed;
        pauseMenu.OnNoPressed += HandleOnPauseMenuNoPressed;
        pauseMenu.SetVisible(false);

    } // end method

    /// <summary>
    /// Initializes that art menu. Subscribes to the events. Sets visibility.
    /// </summary>
    private void InitializeArtMenu()
    {
        artMenu.OnReadyToClose += HandleArtMenuOnReadyToClose;
        artMenu.SetVisible(false);

    } // end method

    /// <summary>
    /// Initializes the victory menu. Subscribes to the events. Sets visibility.
    /// </summary>
    private void InitializeVictoryMenu()
    {
        victoryMenu.OnReadyToReturnToMainMenu += HandleOnReadyToReturnToMainMenu;
        victoryMenu.SetVisible(false);

    } // end method
    
    #endregion
    
    #region UNINITIALIZER METHODS
    
    /// <summary>
    /// Handles the uninitialization for the character controller.
    /// </summary>
    private void UninitializeCharacterController()
    {
        RemoveCharacterControllerInputBindings();
        playerProcessingModule.UnregisterFragment(characterController);
        characterController.OnEnemyCaptured -= HandleOnEnemyCaptured;
        
    } // end method
    
    /// <summary>
    /// Handles the uninitialization for the tracker controller.
    /// </summary>
    private void UninitializeTrackerController()
    {
        trackerController.OnTrackToTargetCompleted -= HandleTrackerOnTrackToTargetCompleted;
        inputModule.UnSubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed,
            trackerController.TrackToTargetWithEvent);
        playerProcessingModule.UnregisterFragment(trackerController);
        
    } // end method
    
    /// <summary>
    /// Handles the uninitialization for non-moment inputs.
    /// </summary>
    private void UninitializeUniversalInputs()
    {
        inputModule.UnSubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed, HandleOnJumpPressed);
        inputModule.UnSubscribeToInputEvent(EInputType.Escape, EInputExecutionType.InputPressed, HandleOnEscapePressed);
        
    } // end method
    
    /// <summary>
    /// Handles the uninitialization of the enemy spawners.
    /// </summary>
    private void UninitializeEnemySpawners()
    {
        leftActorSpawningModule.FragmentReadyToSpawn -= HandleOnFragmentReadyToSpawnLeft;
        leftActorSpawningModule.SpawningCompleted -= HandleOnSpawningCompleted;
        rightActorSpawningModule.FragmentReadyToSpawn -= HandleOnFragmentReadyToSpawnRight;
        rightActorSpawningModule.SpawningCompleted -= HandleOnSpawningCompleted;
        enemyProcessingModule.UnregisterFragment(leftActorSpawningModule);
        enemyProcessingModule.UnregisterFragment(rightActorSpawningModule);

    } // end methods
    
    /// <summary>
    /// Uninitializes the pause menu. Unsubscribes to the events.
    /// </summary>
    private void UninitializePauseMenu()
    {
        pauseMenu.OnYesPressed -= HandleOnPauseMenuYesPressed;
        pauseMenu.OnNoPressed -= HandleOnPauseMenuNoPressed;

    } // end method

    /// <summary>
    /// Uninitializes the art menu. Unsubscribes to the events.
    /// </summary>
    private void UninitializeArtMenu()
    {
        artMenu.OnReadyToClose -= HandleArtMenuOnReadyToClose;
        
    } // end method

    /// <summary>
    /// Uninitializes the victory menu. Unsubscribes from the events.
    /// </summary>
    private void UninitializeVictoryMenu()
    {
        victoryMenu.OnReadyToReturnToMainMenu -= HandleOnReadyToReturnToMainMenu;

    } // end method
    
    #endregion
    
    #region ENABLER METHODS

    /// <summary>
    /// Enables the input processing for the input module.
    /// </summary>
    private void EnableInputModuleProcessing()
    {
        inputModule.ToggleAllInputProcessing(true);
        
    } // end method

    /// <summary>
    /// Enables the player processor.
    /// </summary>
    private void EnablePlayerProcessor()
    {
        playerProcessingModule.EnablePhysicsProcessing(true);
        playerProcessingModule.SetProcessingMode(EProcessingModuleMode.PausableProcessing);

    } // end method
    
    /// <summary>
    /// Enables the enemy processor.
    /// </summary>
    private void EnableEnemyProcessor()
    {
        enemyProcessingModule.EnablePhysicsProcessing(true);
        enemyProcessingModule.SetProcessingMode(EProcessingModuleMode.PausableProcessing);
        
    } // end method

    /// <summary>
    /// Enables the art menu.
    /// </summary>
    /// <param name="identifier">The identifier of the art to be loaded</param>
    private void EnableArtMenu(string identifier)
    {
        // Pausing
        GetTree().SetPause(true);
        DisableEnemyProcessor();
        DisablePlayerProcessor();
        inputModule.ToggleAllInputProcessing(false);
        inputModule.ToggleInputProcessing(EInputType.Escape, true);
        
        // Art menu configuration
        isInArtMenu = true;
        artMenu.SetArtworkInformation(identifier);
        artMenu.SetVisible(true);
        artMenu.LoadArtworkDisplay();

    } // end method
    
    #endregion
    
    #region DISABLER METHODS
    
    /// <summary>
    /// Disables the input processing for the input module.
    /// </summary>
    private void DisableInputModuleProcessing()
    {
        inputModule.ToggleAllInputProcessing(false);
        
    } // end method
    
    /// <summary>
    /// Handles the uninitialization of the enemy processor.
    /// </summary>
    private void DisableEnemyProcessor()
    {
        enemyProcessingModule.EnablePhysicsProcessing(false);
        
    } // end method

    /// <summary>
    /// Disables the player processor.
    /// </summary>
    private void DisablePlayerProcessor()
    {
        playerProcessingModule.EnablePhysicsProcessing(false);
         
    } // end method

    /// <summary>
    /// Disables the art menu.
    /// </summary>
    private void DisableArtMenu()
    {
        isInArtMenu = false;
        
        artMenu.SetVisible(false);
        ToggleMouseCursor(false);

        if (spawnerCount == 0)
        {
            isVictory = true;
            HandleVictory();
            
            // Return to avoid unpausing.
            return;
        }
        
        // Unpause
        pauseMenu.SetVisible(false);
        GetTree().SetPause(false);
        EnableEnemyProcessor();
        EnablePlayerProcessor();
        inputModule.ToggleAllInputProcessing(true);
        
    } // end method
    
    #endregion
    
    #region HANDLER METHODS
    
        /// <summary>
    /// Handler for jump being pressed.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the event signal</param>
    private void HandleOnJumpPressed(object sender, EventArgs args)
    {
        // Pause all inputs besides escape.
        inputModule.ToggleAllInputProcessing(false);
        inputModule.ToggleInputProcessing(EInputType.Escape, true);
        characterController.ToggleMovementEnabled(false);
        
        // Do a quick calculation to guess the tracker controller's Z-Index order based on character controller target.
        if ((GetViewport().GetCanvasTransform() * characterController.GlobalPosition).Y >= halfWayPointOfScreen)
        {
            trackerController.ZIndex = frontRowZIndex - 1;
        }
        else
        {
            trackerController.ZIndex = backRowZIndex - 1;
        }

    } // end method

    /// <summary>
    /// Handler for escape being pressed.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the event signal</param>
    private void HandleOnEscapePressed(object sender, EventArgs args)
    {
        // Ignore escape attempts when the game is won to prevent unwanted menu closing actions.
        if (isVictory) return;
        
        if (isInArtMenu)
        {
            DisableArtMenu();
            AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Close.wav");
            return;
        }
        
        if (GetTree().Paused)
        {
            pauseMenu.SetVisible(false);
            AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Close.wav");
            ToggleMouseCursor(false);
            GetTree().SetPause(false);
            EnableEnemyProcessor();
            EnablePlayerProcessor();
            inputModule.ToggleAllInputProcessing(true);
            
        }
        else
        {
            pauseMenu.SetVisible(true);
            AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Open.wav");
            ToggleMouseCursor(true);
            GetTree().SetPause(true);
            DisableEnemyProcessor();
            DisablePlayerProcessor();
            inputModule.ToggleAllInputProcessing(false);
            inputModule.ToggleInputProcessing(EInputType.Escape, true);
        }

    } // end method

    /// <summary>
    /// Handler for the tracker on target reached being fired.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the event signal</param>
    private void HandleTrackerOnTrackToTargetCompleted(object sender, EventArgs args)
    {
        // Re-enable all inputs.
        inputModule.ToggleAllInputProcessing(true);
        characterController.ToggleMovementEnabled(true);
        
    } // end method

    /// <summary>
    /// Handler for fragments ready to be spawned.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the event signal</param>
    private void HandleOnFragmentReadyToSpawnLeft(object sender, EventArgs args)
    {
        FPoolableActorFragment frag = leftActorSpawningModule.TryGetActorFragment();

        if (frag == null) return;
        enemyProcessingModule.RegisterFragment(frag, EProcessingFragmentType.Physics);
        frag.OnReadyToDespawn += HandleOnReadyToDespawn;
        frag.OnReadyToDestroy += HandleOnReadyToDestroy;
        frag.ZIndex = backRowZIndex;
        frag.SetMovementSpeed(movementSpeedBackRow);
        frag.ToggleMovement(true);

    } // end method
    
    /// <summary>
    /// Handler for fragments ready to be spawned.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the event signal</param>
    private void HandleOnFragmentReadyToSpawnRight(object sender, EventArgs args)
    {
        FPoolableActorFragment frag = rightActorSpawningModule.TryGetActorFragment();

        if (frag == null) return;
        enemyProcessingModule.RegisterFragment(frag, EProcessingFragmentType.Physics);
        frag.OnReadyToDespawn += HandleOnReadyToDespawn;
        frag.OnReadyToDestroy += HandleOnReadyToDestroy;
        frag.ZIndex = frontRowZIndex;
        frag.SetMovementSpeed(movementSpeed);
        frag.ToggleMovement(true);

    } // end method

    /// <summary>
    /// Handler for On Ready To Despawn being sent from a FPoolableActorFragment.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the event signal</param>
    private void HandleOnReadyToDespawn(object sender, EventArgs args)
    {
        FPoolableActorFragment frag = sender as FPoolableActorFragment;
        if (frag == null) return;
        frag.ToggleMovement(false);
        enemyProcessingModule.UnregisterFragment(frag);
        frag.OnReadyToDespawn -= HandleOnReadyToDespawn;
        frag.OnReadyToDestroy -= HandleOnReadyToDespawn;
        
    } // end method

    /// <summary>
    /// Handler for OnReadyToDestroy being sent from a FPoolableActorFragment.
    /// </summary>
    /// <param name="sender">The object that fired the event signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReadyToDestroy(object sender, EventArgs args)
    {
        FPoolableActorFragment frag = sender as FPoolableActorFragment;
        if (frag == null) return;
        frag.ToggleMovement(false);
        enemyProcessingModule.UnregisterFragment(frag);
        frag.OnReadyToDespawn -= HandleOnReadyToDespawn;
        frag.OnReadyToDestroy -= HandleOnReadyToDespawn;
        
        // Handle Destruction
        if (frag.IsReadyForDeletion)
        {
            EnableArtMenu((frag as ASubwoofer)?.GetIdenitifer());
            ToggleMouseCursor(true);
        }
        
    } // end method

    /// <summary>
    /// Handler for the OnSpawningCompleted event sent by the SpawningModule.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnSpawningCompleted(object sender, EventArgs args)
    {
        spawnerCount--;
        
    } // end method

    /// <summary>
    /// Handles the OnEnemyCaptured event sent by the character controller.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="enemyZIndex">The Z Index of the object to be captured</param>
    private void HandleOnEnemyCaptured(object sender, int enemyZIndex)
    {
        if (enemyZIndex == backRowZIndex)
        {
            trackerController.ZIndex = backRowZIndex - 1;
        }
        else
        {
            trackerController.ZIndex = frontRowZIndex - 1;
        }
        
        AudioModule.Instance.PlayNotifyChannel("res://Assets/Audio/SW_Collected.wav");
        
    } // end method

    /// <summary>
    /// Handler for the OnYesPressed event sent by the pause menu.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnPauseMenuYesPressed(object sender, EventArgs args)
    {
        OnReadyToReturnToMainMenu?.Invoke(this, false);
        
    } // end method

    /// <summary>
    /// Handler for the OnNoPressed event sent by the pause menu.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnPauseMenuNoPressed(object sender, EventArgs args)
    {
        HandleOnEscapePressed(sender, args);
        
    } // end method

    /// <summary>
    /// Handler for the OnReadyToClose event sent by the art menu.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleArtMenuOnReadyToClose(object sender, EventArgs args)
    {
        DisableArtMenu();
        
        AudioModule.Instance.PlayUserInterfaceWindowChannel("res://Assets/Audio/UI_WND_Close.wav");
        
    } // end method

    /// <summary>
    /// Handler for the OnReadyToReturnToMainMenu event sent by the victory menu.
    /// </summary>
    /// <param name="sender">The object that sent the vent signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnReadyToReturnToMainMenu(object sender, EventArgs args)
    {
        ToggleMouseCursor(true);
        OnReadyToReturnToMainMenu?.Invoke(this, true);
        
    } // end method
    
    #endregion
    
    #region HELPER METHODS
    
    /// <summary>
    /// Sets up the character controller input bindings.
    /// </summary>
    private void SetupCharacterControllerInputBindings()
    {
        inputModule.SubscribeToInputEvent(EInputType.MoveLeft, EInputExecutionType.InputPressed,
            characterController.HandleMovementInputPressed);
        inputModule.SubscribeToInputEvent(EInputType.MoveRight, EInputExecutionType.InputPressed,
            characterController.HandleMovementInputPressed);
        inputModule.SubscribeToInputEvent(EInputType.MoveUp, EInputExecutionType.InputPressed,
            characterController.HandleMovementInputPressed);
        inputModule.SubscribeToInputEvent(EInputType.MoveDown, EInputExecutionType.InputPressed,
            characterController.HandleMovementInputPressed);
        inputModule.SubscribeToInputEvent(EInputType.MoveLeft, EInputExecutionType.InputReleased,
            characterController.HandleMovementInputReleased);
        inputModule.SubscribeToInputEvent(EInputType.MoveRight, EInputExecutionType.InputReleased,
            characterController.HandleMovementInputReleased);
        inputModule.SubscribeToInputEvent(EInputType.MoveUp, EInputExecutionType.InputReleased,
            characterController.HandleMovementInputReleased);
        inputModule.SubscribeToInputEvent(EInputType.MoveDown, EInputExecutionType.InputReleased,
            characterController.HandleMovementInputReleased);
        inputModule.SubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed,
            characterController.HandleOnJumpPressed);

    } // end method

    /// <summary>
    /// Removes all the character controller input bindings.
    /// </summary>
    private void RemoveCharacterControllerInputBindings()
    {
        inputModule.UnSubscribeToInputEvent(EInputType.MoveLeft, EInputExecutionType.InputPressed,
            characterController.HandleMovementInputPressed);
        inputModule.UnSubscribeToInputEvent(EInputType.MoveRight, EInputExecutionType.InputPressed,
            characterController.HandleMovementInputPressed);
        inputModule.UnSubscribeToInputEvent(EInputType.MoveUp, EInputExecutionType.InputPressed,
            characterController.HandleMovementInputPressed);
        inputModule.UnSubscribeToInputEvent(EInputType.MoveDown, EInputExecutionType.InputPressed,
            characterController.HandleMovementInputPressed);
        inputModule.UnSubscribeToInputEvent(EInputType.MoveLeft, EInputExecutionType.InputReleased,
            characterController.HandleMovementInputReleased);
        inputModule.UnSubscribeToInputEvent(EInputType.MoveRight, EInputExecutionType.InputReleased,
            characterController.HandleMovementInputReleased);
        inputModule.UnSubscribeToInputEvent(EInputType.MoveUp, EInputExecutionType.InputReleased,
            characterController.HandleMovementInputReleased);
        inputModule.UnSubscribeToInputEvent(EInputType.MoveDown, EInputExecutionType.InputReleased,
            characterController.HandleMovementInputReleased);
        inputModule.UnSubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed,
            characterController.HandleOnJumpPressed);
        
    } // end method

    /// <summary>
    /// Handles the cleanup after victory has been met.
    /// </summary>
    private void HandleVictory()
    {
        victoryMenu.SetVisible(true);
        inputModule.ToggleInputProcessing(EInputType.Escape, false);
        ToggleMouseCursor(true);
        
    } // end method

    /// <summary>
    /// Toggles the mouse cursor on and off.
    /// </summary>
    /// <param name="cursorVisible">True if the mouse cursor should be visible, otherwise false</param>
    private void ToggleMouseCursor(bool cursorVisible)
    {
        DisplayServer.WindowMode windowMode = DisplayServer.WindowGetMode();
        
        bool isFullscreen = windowMode == DisplayServer.WindowMode.ExclusiveFullscreen;
        
        if (isFullscreen)
        {
            Input.MouseMode = cursorVisible ? 
                Input.MouseModeEnum.Confined : Input.MouseModeEnum.ConfinedHidden;
            
        }
        else
        {
            Input.MouseMode = cursorVisible ? 
                Input.MouseModeEnum.Visible : Input.MouseModeEnum.Hidden;
        }

    } // end method
    
    #endregion
    
    #endregion
    
} // end class