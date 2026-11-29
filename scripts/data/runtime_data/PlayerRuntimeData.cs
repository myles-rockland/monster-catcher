using Godot;
using System;

[GlobalClass]
public partial class PlayerRuntimeData : Resource
{
    [Export] public BiomeData CurrentBiome { get; set; }
    [Export] public Godot.Collections.Array<MonsterRuntimeData> OwnedMonsters { get; set; }
}
