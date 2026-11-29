using Godot;
using System;

[GlobalClass]
public partial class Player : Character
{
    [Export] public ForcedIdlePlayerState ForcedIdlePlayerState { get; set; }
    public void ForceIdleState()
    {
        StateMachine.ChangeState(ForcedIdlePlayerState);
    }
}

