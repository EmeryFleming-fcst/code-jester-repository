using Godot;
using System;
using Chimera.Modules.Movement;

/// <summary>
/// A Player controller class for handling various player actions.
/// </summary>
public partial class CPlayerController : CharacterBody2D
{
    #region Export Variables

    [ExportCategory("Settings")] 
    [Export] private bool playAnimationOnStart;
    
    [ExportCategory("References")]
    [Export] private AnimationPlayer animationPlayer;
    [Export] private MMovementModule movementModule;
    
    [ExportCategory("Variables")]
    [Export] private float movementSpeed;

    #endregion
    
    #region Private Variables
    
    private Vector2 movementDirection;
    
    #endregion
    
    #region Godot Methods

    /// <summary>
    /// Called when the object is ready in the scene.
    /// </summary>
    public override void _Ready()
    {
        movementDirection = Vector2.Zero;

    } // end method

    #endregion
    
    #region Public Functions

    public void Setup()
    {
        
    } // end method
    
    public void Process(float delta)
    {
        //movementModule.ProcessMovement(movementDirection, delta);
        
    } // end method

    public void PhysicsProcess(float delta)
    {
        //movementModule.ProcessPhysicsMovement(movementDirection, delta);
        
    } // end method

    public void MoveLeft()
    {
        movementDirection = new Vector2(-1, 0);
        
    } // end method

    public void MoveRight()
    {
        movementDirection = new Vector2(1, 0);
        
    } // end method

    public void MoveUp()
    {
        movementDirection = new Vector2(0, 1);
        
    } // end method

    public void MoveDown()
    {
        movementDirection = new Vector2(0, -1);
        
    } // end method

    public void ClearMovement()
    {
        movementDirection = Vector2.Zero;
        
    } // end method
    
    #endregion

} // end class