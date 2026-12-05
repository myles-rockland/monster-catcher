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
    [Export] public TextureProgressBar EnergyBar { get; set; }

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
        EnergyBar.MaxValue = MonsterRuntimeData.MonsterData.Stats.MaxEP;
        EnergyBar.Value = MonsterRuntimeData.CurrentEP.Value;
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

    public void ChangeHealth(double damageAmount, ElementData attackingElement)
    {
        var modifier = 1f;

        foreach (var item in ElementModifierData.ElementModifiers)
        {
            if (attackingElement == item.AttackingElement
                && MonsterRuntimeData.MonsterData.Element == item.DefendingElement)
            {
                modifier = item.ModifierAgainstDefending;
                break;
            }
        }

        MonsterRuntimeData.CurrentHP.Value -= (int)(damageAmount * modifier);

        var tween = CreateTween();
        tween.TweenProperty(HealthBar, "value", MonsterRuntimeData.CurrentHP.Value, 0.5);
    }

    public void ChangeEnergy(double amount)
    {
        MonsterRuntimeData.CurrentEP.Value += (float)amount;
        MonsterRuntimeData.CurrentEP.Value = Mathf.Clamp(MonsterRuntimeData.CurrentEP.Value, 0f, MonsterRuntimeData.MonsterData.Stats.MaxEP);

        var tween = CreateTween();
        tween.TweenProperty(EnergyBar, "value", MonsterRuntimeData.CurrentEP.Value, 0.5);
    }

    public AttackData GetRandomAttack()
    {
        var attacks = MonsterRuntimeData.MonsterData.Attacks;
        var availableAttacks = new Godot.Collections.Array<AttackData>();

        foreach (var attack in attacks)
        {
            if (attack.Value.Cost <= MonsterRuntimeData.CurrentEP.Value)
            {
                availableAttacks.Add(attack.Value);
            }
        }

        if (availableAttacks.Count > 0)
            return availableAttacks.PickRandom();
        else
            return null;
    }
}