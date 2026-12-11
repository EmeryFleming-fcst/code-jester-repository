using System;
using Godot;
using Chimera.Animations;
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

    #endregion
    
    #region Godot Methods

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        LoadBackground();
        EnableInputModule(true);
        inputModule.SubscribeToInputEvent(EInputType.MoveLeft, EInputExecutionType.InputPressed, TestMethod);
        actorSpawningModule.Initialize();
        actorSpawningModule.FragmentReadyToSpawn += OnFragmentReadyToSpawn;
        actorSpawningModule.SpawningCompleted += HandleOnSpawnComplete;

    } // end method

    public override void _PhysicsProcess(double delta)
    {
        actorSpawningModule.PhysicsProcess(delta);
    }

    #endregion

    #region Private Enabler Methods

    /// <summary>
    /// Enables all the input processing for the input module.
    /// </summary>
    /// <param name="enabled">Whether the processing should be enabled or not</param>
    private void EnableInputModule(bool enabled)
    {
        inputModule.ToggleAllInputProcessing(enabled);
        
    } // end method

    /// <summary>
    /// Enables the processing module.
    /// </summary>
    /// <param name="enabled">Whether the processing module should be enabled or not</param>
    private void EnableProcessingModule(bool enabled)
    {
        processingModule.EnableAllProcessing(enabled);
        
    } // end method
    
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
    
} // end class