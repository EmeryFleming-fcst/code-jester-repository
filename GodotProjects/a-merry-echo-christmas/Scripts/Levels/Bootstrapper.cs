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

    [ExportCategory("Nodes")] 
    [Export] private Node sceneNode;

    #endregion
    
    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        sceneNode.AddChild(mainMenuScene.Instantiate());
        
        base._Ready();
        
    } // end method

    #endregion
    
} // end class