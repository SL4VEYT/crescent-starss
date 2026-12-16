using Godot;
using System;

public partial class Mainbg : Sprite2D
{
    [Export] public float Speed = 3.0f;
    [Export] public float MinScaleY = 0.65f;
    [Export] public float MaxScaleY = 1.25f;

    private float _time;

    public override void _Process(double delta)
    {
        _time += (float)delta * Speed;

        float wave = Mathf.Sin(_time);

        float t = (wave + 1.0f) * 0.5f;

        float targetScaleY = Mathf.Lerp(MinScaleY, MaxScaleY, t);

        Vector2 scale = Scale;
        scale.Y = targetScaleY;
        Scale = scale;
    }
}
