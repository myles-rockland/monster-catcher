using Godot;

[GlobalClass]
public partial class LocationData : Resource
{
    [Export] public string LocationName { get; set; }
    [Export(PropertyHint.File, "*.tscn")] public string Scene { get; set; }
}
