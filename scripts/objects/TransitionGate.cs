using Godot;
using System;

public partial class TransitionGate : Area2D
{
    [Export] public StartTransitionEvent StartTransitionEvent { get; set; }
    [Export] public LocationData CurrentLocation { get; set; }
    [Export] public LocationData TargetLocation { get; set; }
    [Export] public Node2D PlayerSpawn { get; set; }
    [Export] public Character.FacingDirection SpawnFacingDirection { get; set; } = Character.FacingDirection.DOWN;

    private void OnBodyEntered(Player player)
    {
        player.ForceIdleState();
        StartTransitionEvent.Invoke(CurrentLocation, TargetLocation);
    }
}
