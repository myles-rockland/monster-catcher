using Godot;

[GlobalClass]
public partial class BattleSpriteEvent : Resource
{
    [Signal] public delegate void EventInvokedEventHandler(BattleSprite battleSprite);

    public void Invoke(BattleSprite battleSprite)
    {
        EmitSignalEventInvoked(battleSprite);
    }
}
