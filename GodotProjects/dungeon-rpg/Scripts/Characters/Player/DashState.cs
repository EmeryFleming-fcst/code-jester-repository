using Godot;
using System;

public partial class DashState : Node
{
    private Player playerController;
    
    public override void _Ready()
    {
        playerController = GetOwner<Player>();
        
    }

    public override void _Notification(int what)
    {
        base._Notification(what);

        if (what == 5001)
        {
            playerController.AnimationPlayerNode.Play(GameConstants.ANIM_DASH);
            SetPhysicsProcess(true);
        }
        else if (what == 5002)
        {
            SetPhysicsProcess(false);
        }
    }
}
