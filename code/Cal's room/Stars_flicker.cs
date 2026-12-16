using Godot;
using System;

public partial class Stars_flicker : Sprite2D
{
    [Export] float Speed = 2f;
    [Export] float offset = 2f;
    [Export(PropertyHint.Range, "0.0,1.0,0.01")] public float MinAlpha = 0.0f;
    [Export(PropertyHint.Range, "0.0,1.0,0.01")] public float MaxAlpha = 1.0f;

    private float _time;

    public override void _Process(double delta)
    {
        _time += (float)delta * Speed;

        float wave = Mathf.Sin(_time + offset);

        float t = (wave + 1.0f) * 0.5f;

        float alpha = Mathf.Lerp(MinAlpha, MaxAlpha, t);

        Color color = Modulate;
        color.A = alpha;
        Modulate = color;
    }
}
