using System;
using Chimera.Actors;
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
public partial class MainLevel : Node
{
    #region PACKED SCENES
    
    private static readonly PackedScene Background = 
        GD.Load<PackedScene>("res://Scenes/Levels/level_background.tscn");
    private static readonly PackedScene[] EnemyActors =
    [
        GD.Load<PackedScene>("res://Scenes/Actors/NPCs/npc_actor.tscn"),
        GD.Load<PackedScene>("res://Scenes/Actors/NPCs/npc_actor.tscn")
    ];
    
    #endregion
    
    #region Private Variables

    private CAnimatorComponent _backgroundAnimatorComponent;
    
    #endregion
    
    #region Export Variables
    
    [ExportGroup("Parent Node References")]
    [Export] private Node2D backgroundParentNode;

    [ExportGroup("Scene Modules")] 
    [Export] private MInputModule inputModule;
    [Export] private MProcessingModule processingModule;
    [Export] private MActorSpawningModule actorSpawningModule;
    [Export] private CharacterController characterController;
    [Export] private TrackerController trackerController;
    [Export] private MProcessingModule enemyProcessingModule;

    #endregion
    
    #region Godot Methods

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        LoadBackground();
        InitializeCharacterController();
        InitializeTrackerController();
        InitializeUniversalInputs();
        InitializeEnemySpawners();
        InitializeEnemyProcessor();
        
        EnableInputModuleProcessing();

    } // end method

    public override void _PhysicsProcess(double delta)
    {
        characterController.PhysicsProcess(delta);
        trackerController.PhysicsProcess(delta);
        actorSpawningModule.PhysicsProcess(delta);
        
    }

    #endregion
    
    #region Private Loading Methods

    /// <summary>
    /// Loads the background image into place.
    /// </summary>
    private void LoadBackground()
    {
        // Instantiate the node.
        Node node = Background.Instantiate();
        
        // Get a stored reference to it.
        _backgroundAnimatorComponent = node as CAnimatorComponent;
        
        // Add it to the scene.
        backgroundParentNode.AddChild(node);
        _backgroundAnimatorComponent?.PlayAnimation();

    } // end method
    
    #endregion
    
    #region PRIVATE METHODS

    /// <summary>
    /// Enables the input processing for the input module.
    /// </summary>
    private void EnableInputModuleProcessing()
    {
        inputModule.ToggleAllInputProcessing(true);
        
    } // end method

    /// <summary>
    /// Disables the input processing for the input module.
    /// </summary>
    private void DisableInputModuleProcessing()
    {
        inputModule.ToggleAllInputProcessing(false);
        
    } // end method
    
    #endregion
    
    #region COMPLETED METHODS

    /// <summary>
    /// Handles the initialization for non-movement inputs.
    /// </summary>
    private void InitializeUniversalInputs()
    {
        inputModule.SubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed, HandleOnJumpPressed);
        inputModule.SubscribeToInputEvent(EInputType.Escape, EInputExecutionType.InputPressed, HandleOnEscapePressed);

    } // end method

    /// <summary>
    /// Handles the uninitialization for non-moment inputs.
    /// </summary>
    private void UninitializeUniversalInputs()
    {
        inputModule.SubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed, HandleOnJumpPressed);
        inputModule.SubscribeToInputEvent(EInputType.Escape, EInputExecutionType.InputPressed, HandleOnEscapePressed);
        
    } // end method

    /// <summary>
    /// Handles the initialization for the tracker controller.
    /// </summary>
    private void InitializeTrackerController()
    {
        trackerController.Initialize(characterController);
        trackerController.OnTrackToTargetCompleted += HandleTrackerOnTrackToTargetCompleted;
        inputModule.SubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed,
            trackerController.TrackToTargetWithEvent);

    } // end method

    /// <summary>
    /// Handles the uninitialization for the tracker controller.
    /// </summary>
    private void UninitializeTrackerController()
    {
        trackerController.OnTrackToTargetCompleted += HandleTrackerOnTrackToTargetCompleted;
        inputModule.UnSubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed,
            trackerController.TrackToTargetWithEvent);
        
    } // end method

    /// <summary>
    /// Handles the initialization for the character controller.
    /// </summary>
    private void InitializeCharacterController()
    {
        characterController.Initialize(trackerController);
        SetupCharacterControllerInputBindings();
        characterController.EnableController();
        
    } // end method

    /// <summary>
    /// Handles the uninitialization for the character controller.
    /// </summary>
    private void UninitializeCharacterController()
    {
        RemoveCharacterControllerInputBindings();
        
    } // end method

    /// <summary>
    /// Handles the initialization of the enemy spawners.
    /// </summary>
    private void InitializeEnemySpawners()
    {
        actorSpawningModule.Initialize(
            PSpawningModuleParams.IndefinitePooled,
            0.0f, 
            5.0f,
            EnemyActors, 
            Vector2.Left);
        actorSpawningModule.FragmentReadyToSpawn += HandleOnFragmentReadyToSpawn;
        actorSpawningModule.SpawningCompleted += HandleOnSpawningCompleted;

    } // end method

    /// <summary>
    /// Handles the uninitialization of the enemy spawners.
    /// </summary>
    private void UninitializeEnemySpawners()
    {
        actorSpawningModule.FragmentReadyToSpawn -= HandleOnFragmentReadyToSpawn;

    } // end methods

    /// <summary>
    /// Handles the initialization of the enemy processor.
    /// </summary>
    private void InitializeEnemyProcessor()
    {
        enemyProcessingModule.EnablePhysicsProcessing(true);
        enemyProcessingModule.SetProcessingMode(EProcessingModuleMode.PausableProcessing);
        
    } // end method

    /// <summary>
    /// Handles the uninitialization of the enemy processor.
    /// </summary>
    private void UninitializeEnemyProcessor()
    {
        enemyProcessingModule.EnablePhysicsProcessing(false);
        
    } // end method
    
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

    } // end method

    /// <summary>
    /// Handler for escape being pressed.
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the event signal</param>
    private void HandleOnEscapePressed(object sender, EventArgs args)
    {
        // Pause the game.
        GD.Print("OnEscapePressed");
        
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
    private void HandleOnFragmentReadyToSpawn(object sender, EventArgs args)
    {
        FPoolableActorFragment frag = actorSpawningModule.TryGetActorFragment();

        if (frag == null) return;
        enemyProcessingModule.RegisterFragment(frag, EProcessingFragmentType.Physics);
        frag.OnReadyToDespawn += HandleOnReadyToDespawn;
        frag.OnReadyToDestroy += HandleOnReadyToDespawn;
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
    /// </summary>
    /// <param name="sender">The object that sent the event signal</param>
    /// <param name="args">The arguments passed by the sender</param>
    private void HandleOnSpawningCompleted(object sender, EventArgs args)
    {
        GD.Print("Game Over");
        
    } // end method
    
    #endregion
    
} // end class