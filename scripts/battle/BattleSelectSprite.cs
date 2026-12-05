using Godot;
using System;

[GlobalClass]
public partial class BattleSelectSprite : Sprite2D
{
    [Export] public EventWithVariant CancelEvent;
    [Export] public EventWithThreeVariants UseEvent;

    [Export] public Texture2D AttackTexture { get; set; }
    [Export] public Texture2D CatchTexture { get; set; }

    private Node2D target;
    private Variant info;
    private BattleMenuState battleMenuState;

    private int index;

    public override void _Ready()
    {
        Hide();
    }

    public void Activate(Node2D newTarget, Variant newInfo, BattleMenuState newState)
    {
        Show();
        target = newTarget;
        info = newInfo;
        battleMenuState = newState;
        Texture = newState switch
        {
            AttackBattleMenuState => AttackTexture,
            CatchBattleMenuState => CatchTexture,
            _ => null
        };

        GlobalPosition = (target.GetChild(index) as Node2D).GlobalPosition;
    }

    public override void _Input(InputEvent @event)
    {
        if (Visible)
        {
            if (Input.IsActionJustPressed("ui_down")
                || Input.IsActionJustPressed("ui_up"))
            {
                var direction = Input.GetAxis("ui_up", "ui_down");
                index = (int)Mathf.PosMod(index + direction, target.GetChildCount());
                GlobalPosition = (target.GetChild(index) as Node2D).GlobalPosition;
            }

            if (Input.IsActionJustPressed("ui_cancel"))
            {
                Hide();
                CancelEvent.Invoke(battleMenuState);
            }

            if (Input.IsActionJustPressed("ui_accept"))
            {
                UseEvent.Invoke(index, info, battleMenuState);
                Hide();
            }
        }
    }
}
