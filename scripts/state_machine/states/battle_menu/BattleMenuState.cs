using Godot;

public partial class BattleMenuState : State
{
    [Export] public BattleMenu BattleMenu { get; set; }

    public override void Enter()
    {
        base.Enter();
        foreach (var node in BattleMenu.GetChildren())
        {
            if (node is CanvasItem canvasItem)
                canvasItem.Hide();
        }
    }
}
