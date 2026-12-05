using Godot;

[GlobalClass]
public partial class ElementModifierDataItem : Resource
{
    [Export] public ElementData AttackingElement { get; set; }
    [Export] public ElementData DefendingElement { get; set; }
    [Export] public float ModifierAgainstDefending { get; set; }
}