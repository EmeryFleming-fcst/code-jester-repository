using Godot;
namespace Chimera.Actors;

/// <summary>
/// An implementation of AMovingActor for the subwoofer class.
/// </summary>
public partial class ASubwoofer : AMovingActor
{
    #region Export Variables

    [Export] private Sprite2D shadowSprite;
    [Export] private AnimationPlayer baseAnimationPlayer;
    [Export] private AnimationPlayer shadowAnimationPlayer;

    #endregion
    
    #region Public Methods

    public override void _Ready()
    {
        base._Ready();
        movementModule.ToggleMovementEnabled(false);
        
    } // end method

    public override void _PhysicsProcess(double delta)
    {
        movementModule.MoveActiveFragment(movementDirection, delta);
    }

    /// <summary>
    /// Moves the Subwoofer actor through physics processing.
    /// </summary>
    /// <param name="delta">The delta time value</param>
    public override void PhysicsProcess(double delta)
    {
        //movementModule.MoveActiveFragment(movementDirection, delta);
        
    } // end method
    
    #endregion

    public override void OnFragmentSpawn()
    {
        GD.Print(("I was Spawned, YAY"));
    }

    public override void OnFragmentRelease()
    {
        //throw new System.NotImplementedException();
    }
    
} // end class