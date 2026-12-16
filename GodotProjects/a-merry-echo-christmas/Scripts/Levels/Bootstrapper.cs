using System;
using Chimera.Animations;
using Chimera.UI;
using Godot;

/// <summary>
/// A Bootstrapper class for Echo's Christmas Project. This should be the first script loaded by the game
/// and should stay alive throughout it's entire life cycle.
/// </summary>
public partial class Bootstrapper : Node
{
    #region EXPORT VARIABLES
    
    [ExportCategory("Packed Scenes")]
    [Export] private PackedScene mainMenuScene;
    [Export] private PackedScene mainLevelScene;
    [Export] private PackedScene backgroundScene;

    [ExportCategory("Nodes")] 
    [Export] private Node sceneNode;
    [Export] private Node backgroundParentNode;

    #endregion
    
    #region PRIVATE VARIABLES

    private CAnimatorComponent backgroundAnimatorComponent;
    private LevelLoader mainLevel;
    private MainMenu mainMenu;
    
    
    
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
    
    #region PRIVATE METHODS

    /// <summary>
    /// Initializes the main level scene.
    /// </summary>
    private void InitializeMainLevelScene()
    {
        ulong start = Time.GetTicksUsec();
        
        Node node = mainLevelScene.Instantiate();
        GD.Print($"Instantiate: {(Time.GetTicksUsec() - start) / 1000.0} ms");
        mainLevel = (LevelLoader)node;
        mainLevel.OnReadyToReturnToMainMenu += HandleOnReadyToReturnToMainMenu;
        sceneNode.AddChild(mainLevel);
        GD.Print($"AddChild: {(Time.GetTicksUsec() - start) / 1000.0} ms");

    } // end method

    /// <summary>
    /// Initializes the main menu scene.
    /// </summary>
    private void InitializeMainMenuScene()
    {
        Node node = mainMenuScene.Instantiate();
        mainMenu = (MainMenu)node;
        mainMenu.OnStartGameBtnPressed += HandleOnStartGameBtnPressed;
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
    
    #endregion
    
} // end class