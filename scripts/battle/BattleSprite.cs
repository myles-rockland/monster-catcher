using Godot;
using System;

[GlobalClass]
public partial class BattleSprite : Sprite2D
{
    [Export] public Label MonsterNameLabel { get; set; }
    [Export] public TextureProgressBar ReadyProgressBar { get; set; }
    [Export] public BattleSpriteEvent MonsterReadyBarFilledEvent { get; set; }
    [Export] public BattleSpriteEvent BattleSpriteIsReadyEvent { get; set; }
    [Export] public AnimationPlayer AnimationPlayer { get; set; }

    [Export] public Event UnpauseMonstersEvent { get; set; }

    [Export] public ElementModifierData ElementModifierData { get; set; }

    [Export] public TextureProgressBar HealthBar { get; set; }

    public MonsterRuntimeData MonsterRuntimeData { get; set; }
    public bool IsPlayable = true;

    private bool paused = false;

    private AnimationMixer.AnimationFinishedEventHandler onAnimationFinished;

    public override void _EnterTree()
    {
        base._EnterTree();
        MonsterReadyBarFilledEvent.EventInvoked += OnMonsterReadyBarFilled;
        UnpauseMonstersEvent.EventInvoked += OnUnpauseMonstersEvent;
    }

    public override void _ExitTree()
    {
        UnpauseMonstersEvent.EventInvoked -= OnUnpauseMonstersEvent;
        MonsterReadyBarFilledEvent.EventInvoked -= OnMonsterReadyBarFilled;
        base._ExitTree();
    }

    private void OnMonsterReadyBarFilled(BattleSprite battleSprite)
    {
        paused = true;
        if (battleSprite == this)
        {
            ReadyProgressBar.Value = 0;
            BattleSpriteIsReadyEvent.Invoke(this);
        }
    }

    private void OnUnpauseMonstersEvent()
    {
        paused = false;
    }

    public void Setup(Vector2 globalPosition, bool isPlayer, MonsterRuntimeData monsterRuntimeData)
    {
        GlobalPosition = globalPosition;
        FlipH = isPlayer;
        IsPlayable = isPlayer;
        monsterRuntimeData.CurrentHP.Value = monsterRuntimeData.MonsterData.Stats.MaxHP;
        this.MonsterRuntimeData = monsterRuntimeData;
        Texture = monsterRuntimeData.MonsterData.BattleTexture;
        SetupUI();
    }

    private void SetupUI()
    {
        MonsterNameLabel.Text = MonsterRuntimeData.MonsterData.MonsterName;
        HealthBar.MaxValue = MonsterRuntimeData.MonsterData.Stats.MaxHP;
        HealthBar.Value = MonsterRuntimeData.CurrentHP.Value; // Maybe HP carries over from other battles
    }

    public override void _Process(double delta)
    {
        if (!paused)
        {
            ReadyProgressBar.Value += MonsterRuntimeData.MonsterData.Stats.Speed 
                * MonsterRuntimeData.CurrentLevel.Value 
                * delta;
        }
    }

    public void AttackAnimation()
    {
        AnimationPlayer.Play("attack");

        onAnimationFinished = (StringName target) =>
        {
            AnimationPlayer.AnimationFinished -= onAnimationFinished;
            AnimationPlayer.Play("idle");
        };

        AnimationPlayer.AnimationFinished += onAnimationFinished;
    }

    public void ChangeHealth(double damageAmount, ElementData elementData)
    {
        var modifier = ElementModifierData.ModifierAgainstElement[elementData][MonsterRuntimeData.MonsterData.Element];
        MonsterRuntimeData.CurrentHP.Value -= (int)(damageAmount * modifier);

        var tween = CreateTween();
        tween.TweenProperty(HealthBar, "value", MonsterRuntimeData.CurrentHP.Value, 0.5);
    }
}