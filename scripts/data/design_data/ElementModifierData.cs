using Godot;

[GlobalClass]
public partial class ElementModifierData : Resource
{
    [Export] public Godot.Collections.Array<ElementModifierDataItem> ElementModifiers { get; set; }
}
