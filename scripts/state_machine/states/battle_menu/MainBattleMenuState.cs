using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class MainBattleMenuState : BattleMenuState
{
    [Export] public Control MainSelection { get; set; }
    [Export] public float DegreesBetweenButtons { get; set; } = 24f;
    [Export] public Vector2 ButtonDistanceFromMonster { get; set; } = new Vector2(50f, 0f);
    [Export] public Vector2 ButtonOffsetAfterRotation { get; set; } = new Vector2(0f, -8f);

    [Export] public Dictionary<int, BattleMenuState> IndexToBattleMenuState { get; set; } = new Dictionary<int, BattleMenuState>();

    [Export] public Event DefendEvent { get; set; }

    private Action onFrameProcessed;

    public override void Enter()
    {
        base.Enter();
        MainSelection.Show();
        SetupMainButton();
    }

    private void SetupMainButton()
    {
        var loopCount = (BattleMenu.IsTrainerBattle) ? 3 : MainSelection.GetChildCount();
        var multiplier = (BattleMenu.IsTrainerBattle) ? 1f : 1.5f;

        for (int i = 0; i < loopCount; i++)
        {
            var button = MainSelection.GetChild(i) as BattleMainButton;
            var angle = Mathf.DegToRad((DegreesBetweenButtons * i) - DegreesBetweenButtons * multiplier);
            button.Position = ButtonDistanceFromMonster.Rotated(angle) + ButtonOffsetAfterRotation;

            button.CurrentBattleMenuState = this;
            button.TargetBattleMenuState = IndexToBattleMenuState[i];
        }

        if (BattleMenu.IsTrainerBattle)
        {
            (MainSelection.GetChild(-1) as CanvasItem)?.Hide();
        }

        onFrameProcessed = () =>
        {
            (MainSelection.GetChild(0) as Control)?.GrabFocus();

            foreach (var button in MainSelection.GetChildren())
            {
                if (button is BattleMainButton battleMainButton)
                {
                    battleMainButton.BattleMainButtonPressedEvent.EventInvoked -= ButtonHandler; // Safety against double subscription
                    battleMainButton.BattleMainButtonPressedEvent.EventInvoked += ButtonHandler;
                }
            }

            GetTree().ProcessFrame -= onFrameProcessed;
        };

        GetTree().ProcessFrame += onFrameProcessed;
    }

    private void ButtonHandler(BattleMenuState currentBattleMenuState, BattleMenuState targetBattleMenuState)
    {
        GD.Print("Button handler!");
        // Do different things depending on what button was pressed...
        if (currentBattleMenuState is MainBattleMenuState)
        {
            if (targetBattleMenuState is AttackBattleMenuState)
                StateMachine.ChangeState(targetBattleMenuState);

            else if (targetBattleMenuState is DefendBattleMenuState)
                DefendEvent.Invoke();

            else if (targetBattleMenuState is CatchBattleMenuState)
                StateMachine.ChangeState(targetBattleMenuState);
        }
        //if (currentBattleMenuState is MainBattleMenuState && targetBattleMenuState is DefendBattleMenuState)
        //{
        //    DefendEvent.Invoke();
        //}
    }
}
