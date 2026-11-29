using Godot;
using System;

public partial class TransitionLayer : CanvasLayer
{
    [Export] public ColorRect ColorRect { get; set; }
    [Export] public StartTransitionEvent StartTransitionEvent { get; set; }

    public override void _EnterTree()
    {
        base._EnterTree();
        StartTransitionEvent.StartTransition += Transition;
    }

    public override void _ExitTree()
    {
        StartTransitionEvent.StartTransition -= Transition;
        base._ExitTree();
    }

    public override void _Ready()
    {
        ColorRect.Modulate = ColorRect.Modulate with { A = 0.0f };
    }

    private void Transition(LocationData currentLocation, LocationData targetLocation)
    {
        var tween = CreateTween();
        tween.TweenProperty(ColorRect, "modulate:a", 1.0, 0.8);
        tween.TweenInterval(0.5);
        tween.TweenCallback(
            Callable.From(
                () => ChangeScene(currentLocation, targetLocation)
            )
        );
        tween.TweenProperty(ColorRect, "modulate:a", 0.0, 0.8);
    }

    private Action OnSceneChanged;

    private void ChangeScene(LocationData currentLocation, LocationData targetLocation)
    {
        OnSceneChanged = () =>
        {
            if (GetTree().CurrentScene is Level level)
            {
                level.SetPlayerSpawnPositionAndDirection(currentLocation);
            }
            GetTree().SceneChanged -= OnSceneChanged;
        };
        GetTree().SceneChanged += OnSceneChanged;

        GetTree().ChangeSceneToFile(targetLocation.Scene);
    }
}
