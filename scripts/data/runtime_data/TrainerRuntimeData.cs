using Godot;

[GlobalClass]
public partial class TrainerRuntimeData : Resource
{
    [Export] public Godot.Collections.Array<MonsterRuntimeData> OwnedMonsters { get; set; }
}
