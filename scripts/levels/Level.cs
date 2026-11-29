using Godot;
using System;

public partial class Level : Node2D
{
    [Export] public Player Player {  get; set; }
    [Export] public Node2D TransitionGatesParent { get; set; }

    public void SetPlayerSpawnPositionAndDirection(LocationData locationArrivingFrom)
    {
        GD.Print("Setting player global position and direction!");
        foreach (var child in TransitionGatesParent.GetChildren())
        {
            if (child is TransitionGate transitionGate 
                && transitionGate.TargetLocation == locationArrivingFrom)
            {
                Player.GlobalPosition = transitionGate.PlayerSpawn.GlobalPosition;
                Player.facingDirection = Player.directionToVector[transitionGate.SpawnFacingDirection];
                Player.UpdateAnimation("idle_"); // HACK
            }
        }
    }
}
