using Godot;
using System;

public partial class MonsterReadyProgressBar : TextureProgressBar
{
    [Export] public BattleSprite BattleSprite { get; set; }
    [Export] public BattleSpriteEvent MonsterReadyBarFilledEvent { get; set; }

    public override void _EnterTree()
    {
        base._EnterTree();
        ValueChanged += OnValueChanged;
    }

    public override void _ExitTree()
    {
        ValueChanged -= OnValueChanged;
        base._ExitTree();
    }

    private void OnValueChanged(double value)
    {
        if (Value >= MaxValue)
        {
            MonsterReadyBarFilledEvent?.Invoke(BattleSprite);
        }
    }
}
