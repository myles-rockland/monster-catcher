using Godot;
using System;

[GlobalClass]
public partial class BattleAttackButton : Button
{
    public BattleAttackButtonPressedEvent BattleAttackButtonPressedEvent { get; set; }
    public AttackBattleMenuState AttackBattleMenuState { get; set; }
    public AttackData AttackData { get; set; }

    public BattleAttackButton()
    {
        GD.Print("Running BattleAttackButton constructor!");
        BattleAttackButtonPressedEvent = new BattleAttackButtonPressedEvent();
    }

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
        BattleAttackButtonPressedEvent.Invoke(AttackBattleMenuState, AttackData);
    }

    public void Setup(AttackData attackData, AttackBattleMenuState attackBattleMenuState)
    {
        Text = attackData.AttackName;
        AttackData = attackData; // Set "info" to attackData?
        AttackBattleMenuState = attackBattleMenuState;
    }
}
