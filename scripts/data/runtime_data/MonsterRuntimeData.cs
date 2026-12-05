using Godot;

[GlobalClass]
public partial class MonsterRuntimeData : Resource
{
    [Export] public MonsterData MonsterData { get; set; }
    [Export] public IntReference CurrentHP { get; set; }
    [Export] public FloatReference CurrentEP { get; set; }
    [Export] public IntReference CurrentLevel { get; set; }
}