using Godot;

[GlobalClass]
public partial class BattleMenu : Control
{
    [Export] public StateMachine StateMachine { get; set; }
    [Export] public MainBattleMenuState MainBattleMenuState { get; set; }
    [Export] public Control MainSelection { get; set; }

    public bool IsTrainerBattle { get; set; } = false;

    private MonsterRuntimeData monsterRuntimeData;

    public override void _Ready()
    {
        MainSelection.Hide();
    }

    public void Reveal(BattleSprite battleSprite)
    {
        Show();

        StateMachine.ChangeState(MainBattleMenuState);

        GlobalPosition = battleSprite.GlobalPosition;
        monsterRuntimeData = battleSprite.MonsterRuntimeData;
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
}