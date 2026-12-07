using Godot;
using Chimera.Animations;
using Chimera.Modules.Input;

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

    private CAnimator backgroundAnimator;
    
    #endregion
    
    #region Export Variables
    
    [ExportGroup("Parent Node References")]
    [Export] private Node2D backgroundParentNode;

    [ExportGroup("Scene Modules")] 
    [Export] private CInputModule inputModule;

    #endregion
    
    #region Godot Methods

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        LoadBackground();
        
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
        backgroundAnimator = node as CAnimator;
        
        // Add it to the scene.
        backgroundParentNode.AddChild(node);
        backgroundAnimator?.PlayAnimation();

    } // end method
    
    #endregion
    
} // end class