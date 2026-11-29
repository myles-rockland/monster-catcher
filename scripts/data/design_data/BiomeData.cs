using Godot;

[GlobalClass]
public partial class BiomeData : Resource
{
    [Export] public string BiomeName { get; set; }
    [Export] public Texture2D BattleBackgroundTexture { get; set; }
}
