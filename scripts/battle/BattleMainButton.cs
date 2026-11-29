using Godot;
using System;

[GlobalClass]
public partial class BattleMainButton : TextureButton
{
    [Export] public BattleMainButtonPressedEvent BattleMainButtonPressedEvent { get; set; }

    public BattleMenuState CurrentBattleMenuState { get; set; }
    public BattleMenuState TargetBattleMenuState { get; set; }

    public override void _EnterTree()
    {
        base._EnterTree();
        Pressed += OnPressed;
    }

    public override void _ExitTree()
    {
        Pressed -= OnPressed;
        base._ExitTree();
    }

    private void OnPressed()
    {
        BattleMainButtonPressedEvent?.Invoke(CurrentBattleMenuState, TargetBattleMenuState);
    }
}
