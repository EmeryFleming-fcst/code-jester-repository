using Godot;
using System;

/// <summary>
/// A class used by a Pause Menu with a continue button and a return to menu button.
/// </summary>
public partial class PauseMenu : CanvasLayer
{
    #region EVENTS

    public event EventHandler OnReadyToReturnToMainMenu;
    
    #endregion
    
    #region EXPORT VARIABLES

    [Export] private Button resumeBtn;
    [Export] private Button exitBtn;

    #endregion

    #region GODOT METHODS

    /// <inheritdoc/>
    public override void _Ready()
    {
        resumeBtn.Pressed += Resume;
        exitBtn.Pressed += Exit;
        
        base._Ready();
        
    } // end method

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        resumeBtn.Pressed -= Resume;
        exitBtn.Pressed -= Exit;
        OnReadyToReturnToMainMenu = null;
        
        base._ExitTree();
        
    } // end method

    #endregion
    
    #region PUBLIC METHODS

    /// <summary>
    /// Pauses the scene.
    /// </summary>
    public void Pause()
    {
        GetTree().Paused = true;
        
    } // end method
    
    /// <summary>
    /// Resumes the game.
    /// </summary>
    public void Resume()
    {
        GetTree().Paused = false;
        
    } // end method

    /// <summary>
    /// Returns the game to the main menu.
    /// </summary>
    public void Exit()
    {
        OnReadyToReturnToMainMenu?.Invoke(this, EventArgs.Empty);
        
    } // end method
    
    #endregion

} // end class