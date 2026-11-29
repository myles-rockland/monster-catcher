using Godot;

[GlobalClass]
public partial class StartTransitionEvent : Resource
{
    [Signal] public delegate void StartTransitionEventHandler(LocationData currentLocation, LocationData targetLocation);

    public void Invoke(LocationData currentLocation, LocationData targetLocation)
    {
        EmitSignalStartTransition(currentLocation, targetLocation);
    }
}