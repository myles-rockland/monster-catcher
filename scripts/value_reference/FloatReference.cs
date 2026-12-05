using Godot;

[GlobalClass]
public partial class FloatReference : Resource, IValueReference<float>
{
    private float value;

    [Export]
    public float Value
    {
        get
        {
            return value;
        }

        set
        {
            this.value = value;
            EmitChanged();
        }
    }
}