using Godot;
using System;
using System.Collections.Generic;
public partial class Semi_Platform : StaticBody3D
{
    [Export] public CollisionShape3D Shape;
    [Export] public float TopMargin = 0.05f;

    private readonly List<CharacterBody3D> _bodies = new();

    public override void _Ready()
    {
        Shape ??= GetNodeOrNull<CollisionShape3D>("CollisionShape3D");

        foreach (Node node in GetTree().GetNodesInGroup("player"))
        {
            if (node is CharacterBody3D body)
                _bodies.Add(body);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Shape == null) return;

        float platformTopY = GlobalPosition.Y;
        bool shouldCollide = false;

        foreach (CharacterBody3D body in _bodies)
        {
            if (!GodotObject.IsInstanceValid(body)) continue;

            // Allow jumping up through and passing underneath; collide only when descending onto the top
            if (body.Velocity.Y <= 0f && body.GlobalPosition.Y >= platformTopY - TopMargin)
            {
                shouldCollide = true;
                break;
            }
        }

        Shape.Disabled = !shouldCollide;
    }
}
