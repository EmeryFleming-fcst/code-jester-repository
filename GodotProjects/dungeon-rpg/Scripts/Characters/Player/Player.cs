using Godot;
using System;

public partial class Player : CharacterBody3D
{
    [ExportGroup("Required Nodes")]
    [Export] public AnimationPlayer AnimationPlayerNode;
    [Export] public Sprite3D SpriteNode;
    [Export] public StateMachine StateMachine;
    
    public Vector2 Direction = new();

    public override void _PhysicsProcess(double delta)
    {
        Velocity = new(Direction.X, 0, Direction.Y);
        Velocity *= 5;

        MoveAndSlide();
        
        Flip();

    } // end method

    public override void _Input(InputEvent @event)
    {
        Direction = Input.GetVector(GameConstants.INPUT_MOVE_LEFT, 
            GameConstants.INPUT_MOVE_RIGHT, 
            GameConstants.INPUT_MOVE_FORWARD, 
            GameConstants.INPUT_MOVE_BACKWARD);
        
    } // end method

    private void Flip()
    {
        bool isNotMovingHorizontally = Velocity.X == 0;
        if (isNotMovingHorizontally) return;
        
        bool isMovingLeft = Velocity.X < 0;
        
        SpriteNode.FlipH = isMovingLeft;
    }
    
} // end class