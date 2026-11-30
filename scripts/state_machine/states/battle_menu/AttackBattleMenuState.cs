using Godot;
using System;

[GlobalClass]
public partial class AttackBattleMenuState : BattleMenuState
{
    [Export] public GridContainer AttackContainer { get; set; }
    [Export] public PackedScene BattleAttackButtonScene { get; set; }

    [Export] public SelectBattleMenuState SelectBattleMenuState { get; set; }
    [Export] public EventWithTwoVariants SelectEvent { get; set; }

    private Action onFrameProcessed;

    public override void Enter()
    {
        base.Enter();
        GD.Print("Attack");
        AttackContainer.Show();
        SetupAttackButton();
    }

    private void SetupAttackButton()
    {
        foreach (var button in AttackContainer.GetChildren())
        {
            if (button is BattleAttackButton battleAttackButton)
            {
                battleAttackButton.BattleAttackButtonPressedEvent.EventInvoked -= ButtonHandler;
            }
            button.QueueFree();
        }

        foreach (var levelRequirement in BattleMenu.MonsterRuntimeData.MonsterData.Attacks.Keys)
        {
            if (BattleMenu.MonsterRuntimeData.CurrentLevel.Value >= levelRequirement)
            {
                var battleAttackButton = BattleAttackButtonScene.Instantiate() as BattleAttackButton;
                battleAttackButton.Setup(BattleMenu.MonsterRuntimeData.MonsterData.Attacks[levelRequirement], this);
                AttackContainer.AddChild(battleAttackButton);
                battleAttackButton.BattleAttackButtonPressedEvent.EventInvoked += ButtonHandler;
            }
        }

        onFrameProcessed = () =>
        {
            (AttackContainer.GetChild(0) as Control)?.GrabFocus();
            GetTree().ProcessFrame -= onFrameProcessed;
        };

        GetTree().ProcessFrame += onFrameProcessed;
    }

    private void ButtonHandler(BattleMenuState currentBattleMenuState, AttackData attackData)
    {
        if (currentBattleMenuState is AttackBattleMenuState)
        {
            StateMachine.ChangeState(SelectBattleMenuState);
            SelectEvent.Invoke(currentBattleMenuState, attackData);
        }
    }
}
