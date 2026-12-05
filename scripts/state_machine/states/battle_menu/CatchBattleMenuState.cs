using Godot;

[GlobalClass]
public partial class CatchBattleMenuState : BattleMenuState
{
    [Export] public EventWithTwoVariants SelectEvent { get; set; }
    [Export] public AttackBattleMenuState AttackBattleMenuState { get; set; }

    public override void Enter()
    {
        base.Enter();
        SelectEvent.Invoke(this, default);
    }
}