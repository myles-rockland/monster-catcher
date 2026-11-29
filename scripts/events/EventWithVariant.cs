using Godot;

[GlobalClass]
public partial class EventWithVariant : Resource
{
    [Signal] public delegate void EventInvokedEventHandler(Variant variant);

    public void Invoke(Variant variant)
    {
        EmitSignalEventInvoked(variant);
    }
}