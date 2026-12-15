using System;
using Godot;
using Chimera.Animations;
using Chimera.Controllers;
using Chimera.Enums;
using Chimera.Modules.Input;
using Chimera.Modules.Pooling;
using Chimera.Modules.Processing;
using Chimera.Modules.Spawning;

/// <summary>
/// The glue class for the MainLevel of AMerryEchoChristmas.
/// TODO: Maybe remove binding HandleTrackerOnTrackToTargetCompleted
/// </summary>
public partial class LevelLoader : Node
{
    #region PACKED SCENES
    
    private static readonly PackedScene[] EnemyActors =
    [
        GD.Load<PackedScene>("res://Scenes/Actors/NPCs/npc_actor.tscn"),
        GD.Load<PackedScene>("res://Scenes/Actors/NPCs/npc_actor.tscn")
    ];
    
    #endregion
    
    #region EVENTS

    public event EventHandler OnReadyToReturnToMainMenu;
    
    #endregion
    
    #region EXPORT VARIABLES
    
    [ExportCategory("Data")]
    [Export] private Node2D backgroundParentNode;
    [Export] private float actorSpawnDelay;
    [Export] private int spawnerCount;
    [Export] private int backRowZIndex;
    [Export] private int frontRowZIndex;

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

    #endregion
    
    #region PRIVATE VARIABLES

    private CAnimatorComponent backgroundAnimatorComponent;
    private float halfWayPointOfScreen;
    
    #endregion
    
    #region GODOT METHODS

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        halfWayPointOfScreen = GetViewport().GetVisibleRect().Size.Y;
        halfWayPointOfScreen -= halfWayPointOfScreen / 4;
        pauseMenu.SetVisible(false);
        
        // Initialize menus.
        InitializePauseMenu();
        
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

    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        DisableInputModuleProcessing();
        DisableEnemyProcessor();
        DisablePlayerProcessor();
        
        UninitializePauseMenu();
        UninitializeTrackerController();
        UninitializeCharacterController();
        UninitializeUniversalInputs();
        UninitializeEnemySpawners();
        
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
        PackedScene[] firstHalf = EnemyActors[..midPoint];
        PackedScene[] secondHalf = EnemyActors[midPoint..];
        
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
    /// TODO
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the event signal</param>
    private void HandleOnEscapePressed(object sender, EventArgs args)
    {
        if (GetTree().Paused)
        {
            pauseMenu.SetVisible(false);
            GetTree().SetPause(false);
            EnableEnemyProcessor();
            EnablePlayerProcessor();
            inputModule.ToggleAllInputProcessing(true);
            
        }
        else
        {
            pauseMenu.SetVisible(true);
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
        frag.OnReadyToDestroy += HandleOnReadyToDespawn;
        frag.ZIndex = backRowZIndex;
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
        frag.OnReadyToDestroy += HandleOnReadyToDespawn;
        frag.ZIndex = frontRowZIndex;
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
    /// Handler for the OnSpawningCompleted event sent by the SpawningModule.
    /// TODO
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnSpawningCompleted(object sender, EventArgs args)
    {
        spawnerCount--;

        if (spawnerCount == 0)
        {
            GD.Print("Victory");
        }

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
        
    } // end method

    /// <summary>
    /// Handler for the OnYesPressed event sent by the pause menu.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnPauseMenuYesPressed(object sender, EventArgs args)
    {
        OnReadyToReturnToMainMenu?.Invoke(this, EventArgs.Empty);
        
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
    
    #endregion
    
    #endregion
    
} // end class