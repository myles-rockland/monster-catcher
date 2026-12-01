using Godot;

[GlobalClass]
public partial class BattleAttackSprite : Sprite2D
{ 
    public void Play(AttackData attackData, Vector2 globalPosition)
    {
        GlobalPosition = globalPosition;
        Texture = attackData.Texture;
        var tween = CreateTween();
        tween.TweenProperty(this, "visible", true, 0);
        tween.TweenProperty(this, "frame", Hframes - 1, 0.8).From(0);
        tween.TweenProperty(this, "visible", false, 0);
    }
}