using Godot;

[GlobalClass]
public partial class BattleAttackButtonPressedEvent : Resource
{
    [Signal] public delegate void EventInvokedEventHandler(BattleMenuState currentBattleMenuState, AttackData attackData);

    public void Invoke(BattleMenuState currentBattleMenuState, AttackData attackData)
    {
        EmitSignalEventInvoked(currentBattleMenuState, attackData);
    }
}