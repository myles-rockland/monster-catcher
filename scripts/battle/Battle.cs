using Godot;
using System;
using System.Reflection;

[GlobalClass]
public partial class Battle : Node2D
{
    [Export] public Node2D PlayerStartPositionsParent { get; set; }
    [Export] public Node2D EnemyStartPositionsParent { get; set; }

    [Export] public Node2D PlayerBattleSpritesParent { get; set; }
    [Export] public Node2D EnemyBattleSpritesParent { get; set; }

    [Export] public PackedScene BattleSpriteScene { get; set; }
    [Export] public Sprite2D BackgroundSprite { get; set; }

    [Export] public PlayerRuntimeData TestPlayerRuntimeData { get; set; }
    [Export] public TrainerRuntimeData TestTrainerRuntimeData { get; set; }

    [Export] public BattleSpriteEvent BattleSpriteIsReadyEvent { get; set; }
    [Export] public BattleMenu BattleMenu { get; set; }
    [Export] public Event DefendEvent { get; set; }
    [Export] public EventWithTwoVariants SelectEvent { get; set; }
    [Export] public Event UnpauseMonstersEvent { get; set; }

    [Export] public BattleSelectSprite BattleSelectSprite { get; set; }
    [Export] public EventWithVariant CancelEvent { get; set; }
    [Export] public EventWithThreeVariants UseEvent { get; set; }
    [Export] public BattleAttackSprite BattleAttackSprite { get; set; }

    private BattleSprite currentBattleSprite;
    private Action onTimerTimeout;

    public override void _EnterTree()
    {
        base._EnterTree();
        BattleSpriteIsReadyEvent.EventInvoked += OnBattleSpriteIsReady;
        DefendEvent.EventInvoked += OnDefend;
        SelectEvent.EventInvoked += OnSelect;
        CancelEvent.EventInvoked += OnCancel;
        UseEvent.EventInvoked += OnUse;
    }

    public override void _ExitTree()
    {
        UseEvent.EventInvoked -= OnUse;
        CancelEvent.EventInvoked -= OnCancel;
        SelectEvent.EventInvoked -= OnSelect;
        DefendEvent.EventInvoked -= OnDefend;
        BattleSpriteIsReadyEvent.EventInvoked -= OnBattleSpriteIsReady;
        base._ExitTree();
    }

    private void OnBattleSpriteIsReady(BattleSprite battleSprite)
    {
        currentBattleSprite = battleSprite;
        if (currentBattleSprite.IsPlayable)
        {
            BattleMenu.Reveal(currentBattleSprite);
        }
        else
        {
            var attackData = currentBattleSprite.GetRandomAttack();

            if (attackData != null)
            {
                var targetGroup = (attackData.IsOffensive) ? PlayerBattleSpritesParent : EnemyBattleSpritesParent;
                var target = targetGroup.GetChildren().PickRandom() as BattleSprite;
                BattleAttackSprite.Play(attackData, target.GlobalPosition);
                currentBattleSprite.AttackAnimation();

                var damage = attackData.Amount * currentBattleSprite.MonsterRuntimeData.CurrentLevel.Value * 0.25;
                var element = attackData.Element;
                target.ChangeHealth(damage, element);
                currentBattleSprite.ChangeEnergy(-attackData.Cost);
            }

            ContinueBattle();
        }
    }

    private void OnDefend()
    {
        BattleMenu.Finish();
        ContinueBattle();
    }

    private void OnSelect(Variant variant1, Variant variant2)
    {
        if (variant1.As<GodotObject>() is AttackBattleMenuState attackBattleMenuState)
        {
            var attackData = (AttackData)variant2;
            var target = (attackData.IsOffensive) ? EnemyBattleSpritesParent : PlayerBattleSpritesParent;
            BattleSelectSprite.Activate(target, attackData, attackBattleMenuState);
        }
        else if (variant1.As<GodotObject>() is CatchBattleMenuState catchBattleMenuState)
        {
            var target = EnemyBattleSpritesParent;
            BattleSelectSprite.Activate(target, default, catchBattleMenuState);
        }
    }

    private void OnCancel(Variant variant)
    {
        BattleMenu.Cancel(variant);
    }

    private void OnUse(Variant variant1, Variant variant2, Variant variant3)
    {
        var index = (int)variant1;
        // variant2 is info of some kind, maybe AttackData
        var battleMenuState = (BattleMenuState)variant3;

        if (battleMenuState is AttackBattleMenuState attackBattleMenuState)
        {
            var attackData = (AttackData)variant2;
            var targetGroup = (attackData.IsOffensive) ? EnemyBattleSpritesParent : PlayerBattleSpritesParent;
            var target = targetGroup.GetChild(index) as BattleSprite;
            BattleAttackSprite.Play(attackData, target.GlobalPosition);
            currentBattleSprite.AttackAnimation();

            var damage = attackData.Amount * currentBattleSprite.MonsterRuntimeData.CurrentLevel.Value * 0.25;
            var element = attackData.Element;
            target.ChangeHealth(damage, element);
            currentBattleSprite.ChangeEnergy(-attackData.Cost);
        }
        else if (battleMenuState is CatchBattleMenuState catchBattleMenuState)
        {
            var target = EnemyBattleSpritesParent.GetChild(index) as BattleSprite;

            if (target.MonsterRuntimeData.CurrentHP.Value <= target.MonsterRuntimeData.MonsterData.Stats.MaxHP)
            {
                GD.Print("Catch Monster");
                target.QueueFree();
            }
        }
        
        ContinueBattle();
    }

    private void ContinueBattle()
    {
        var timer = GetTree().CreateTimer(0.5);

        onTimerTimeout = () =>
        {
            currentBattleSprite = null;
            UnpauseMonstersEvent.Invoke();
            timer.Timeout -= onTimerTimeout;
        };

        timer.Timeout += onTimerTimeout;
    }

    public override void _Ready()
    {
        BackgroundSprite.Texture = TestPlayerRuntimeData.CurrentBiome.BattleBackgroundTexture;
        SetupBattleSprites(PlayerStartPositionsParent, PlayerBattleSpritesParent, true, TestPlayerRuntimeData.OwnedMonsters);
        SetupBattleSprites(EnemyStartPositionsParent, EnemyBattleSpritesParent, false, TestTrainerRuntimeData.OwnedMonsters);
    }

    private void SetupBattleSprites(Node2D startPositionsParent, Node2D battleSpritesParent, bool isPlayer, Godot.Collections.Array<MonsterRuntimeData> ownedMonsters)
    {
        for (int i = 0; i < startPositionsParent.GetChildCount(); i++)
        {
            if (i < ownedMonsters.Count)
            {
                var startPosition = startPositionsParent.GetChild(i);
                if (startPosition is Marker2D marker)
                {
                    var globalPosition = marker.GlobalPosition;
                    var monsterRuntimeData = ownedMonsters[i];
                    CreateBattleSprite(globalPosition, battleSpritesParent, isPlayer, monsterRuntimeData);
                }
            }
        }
    }

    private void CreateBattleSprite(Vector2 globalPosition, Node2D battleSpritesParent, bool isPlayer, MonsterRuntimeData monsterRuntimeData)
    {
        var battleSprite = BattleSpriteScene.Instantiate() as BattleSprite;
        battleSprite.Setup(globalPosition, isPlayer, monsterRuntimeData);
        battleSpritesParent.AddChild(battleSprite);
    }
}
