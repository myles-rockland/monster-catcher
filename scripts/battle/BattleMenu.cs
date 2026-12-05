using Godot;

[GlobalClass]
public partial class BattleMenu : Control
{
    [Export] public StateMachine StateMachine { get; set; }
    [Export] public MainBattleMenuState MainBattleMenuState { get; set; }
    [Export] public Control MainSelection { get; set; }

    [Export] public Timer StopTimer { get; set; }

    public bool IsTrainerBattle { get; set; } = false;

    public MonsterRuntimeData MonsterRuntimeData { get; private set; }

    public override void _Ready()
    {
        foreach (var node in GetChildren())
        {
            if (node is CanvasItem canvasItem)
                canvasItem.Hide();
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed("ui_cancel") && StopTimer.TimeLeft <= 0)
        {
            if (StateMachine.CurrentState is AttackBattleMenuState
                || StateMachine.CurrentState is SwapBattleMenuState)
            {
                StateMachine.ChangeState(MainBattleMenuState);
            }
        }
    }

    public void Reveal(BattleSprite battleSprite)
    {
        Show();

        StateMachine.ChangeState(MainBattleMenuState);

        GlobalPosition = battleSprite.GlobalPosition;
        MonsterRuntimeData = battleSprite.MonsterRuntimeData;
    }

    public void Finish()
    {
        foreach (var node in GetChildren())
        {
            if (node is CanvasItem canvasItem)
                canvasItem.Hide();

            Hide();
        }
    }

    public void Cancel(Variant newBattleMenuState)
    {
        if (newBattleMenuState.As<GodotObject>() is AttackBattleMenuState attackBattleMenuState)
        {
            StateMachine.ChangeState(attackBattleMenuState);
        }
        else if (newBattleMenuState.As<GodotObject>() is CatchBattleMenuState catchBattleMenuState)
        {
            StateMachine.ChangeState(MainBattleMenuState);
        }

        StopTimer.Start();
    }
}