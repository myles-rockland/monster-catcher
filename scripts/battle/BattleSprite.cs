using Godot;

[GlobalClass]
public partial class BattleSprite : Sprite2D
{
    private MonsterRuntimeData monsterRuntimeData;

    public void Setup(Vector2 globalPosition, bool isPlayer, MonsterRuntimeData monsterRuntimeData)
    {
        GlobalPosition = globalPosition;
        FlipH = isPlayer;
        this.monsterRuntimeData = monsterRuntimeData;
        Texture = monsterRuntimeData.MonsterData.BattleTexture;
    }
}