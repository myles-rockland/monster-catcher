using Godot;

[GlobalClass]
public partial class BattleMainButtonPressedEvent : Resource
{
    [Signal] public delegate void EventInvokedEventHandler(BattleMenuState currentBattleMenuState, BattleMenuState targetBattleMenuState);

    public void Invoke(BattleMenuState currentBattleMenuState, BattleMenuState targetBattleMenuState)
    {
        EmitSignalEventInvoked(currentBattleMenuState, targetBattleMenuState);
    }
}
