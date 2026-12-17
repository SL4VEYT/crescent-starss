using Godot;
using System;
using System.ComponentModel;

public partial class HitboxKursora : Area2D
{
[Export] private float xOffset = -4;
[Export] private float yOffset = 4;
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Hidden;
        ZIndex = 4097;
    }
     public override void _Process(double delta)
    {
        Vector2 mousePos = GetGlobalMousePosition();
        GlobalPosition = new Vector2(mousePos.X - xOffset, mousePos.Y);
    }
    
}
