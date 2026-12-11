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
/// </summary>
public partial class MainLevel : Node
{
    #region PackedScene References
    
    private static readonly PackedScene Background = 
        GD.Load<PackedScene>("res://Scenes/Levels/level_background.tscn");
    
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

    #endregion
    
    #region Godot Methods

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        LoadBackground();
        SetupCharacterControllerInputBindings();
        InitializeCharacterController();
        InitializeTrackerController();
        InitializeUniveralInputs();
        EnableInputModuleProcessing();

    } // end method

    public override void _PhysicsProcess(double delta)
    {
        characterController.PhysicsProcess(delta);
        trackerController.PhysicsProcess(delta);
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

    private void TestMethod(object context, EventArgs args)
    { 
        FPoolableActorFragment thing =  actorSpawningModule.TryGetActorFragment();
        GD.Print(thing);
        
    }

    private void OnFragmentReadyToSpawn(object sender, EventArgs args)
    {
        GD.Print("ReadyToSpawn");
        //SetPhysicsProcess(false);
        
    }

    private void HandleOnSpawnComplete(object sender, EventArgs args)
    {
        GD.Print("Spawning Complete");
        SetPhysicsProcess(false);
    }
    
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

    private void InitializeUniveralInputs()
    {
        
    } // end method

    private void UnitializeUniveralInputs()
    {
        
    } // end method

    /// <summary>
    /// Handles the initialization for the tracker controller.
    /// </summary>
    private void InitializeTrackerController()
    {
        trackerController.Initialize(characterController);
        inputModule.SubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed,
            trackerController.TrackToTargetWithEvent);

    } // end method

    /// <summary>
    /// Handles the uninitialization for the tracker controller.
    /// </summary>
    private void UninitializeTrackerController()
    {
        inputModule.UnSubscribeToInputEvent(EInputType.Jump, EInputExecutionType.InputPressed,
            trackerController.TrackToTargetWithEvent);
        
    } // end method

    /// <summary>
    /// Handles the initialization for the character controller.
    /// </summary>
    private void InitializeCharacterController()
    {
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
        
    } // end method
    
    #endregion
    
} // end class