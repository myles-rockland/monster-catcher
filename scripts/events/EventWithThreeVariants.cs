using Godot;

[GlobalClass]
public partial class EventWithThreeVariants : Resource
{
    [Signal] public delegate void EventInvokedEventHandler(Variant variant1, Variant variant2, Variant variant3);

    public void Invoke(Variant variant1, Variant variant2, Variant variant3)
    {
        EmitSignalEventInvoked(variant1, variant2, variant3);
    }
}