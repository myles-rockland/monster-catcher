using Godot;
using System;

[GlobalClass]
public partial class TrainerData : Resource
{
    [Export] public string TrainerName { get; set; }
    
    public bool IsDefeated { get; set; } = false;
}
