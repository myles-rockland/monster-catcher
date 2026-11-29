using Godot;
using System;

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
