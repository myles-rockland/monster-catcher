using Godot;

[GlobalClass]
public partial class EventWithTwoVariants : Resource
{
    [Signal] public delegate void EventInvokedEventHandler(Variant variant1, Variant variant2);

    public void Invoke(Variant variant1, Variant variant2)
    {
        EmitSignalEventInvoked(variant1, variant2);
    }
}
