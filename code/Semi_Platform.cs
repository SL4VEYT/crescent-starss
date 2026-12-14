using Godot;
using System;
using System.Collections.Generic;
public partial class Semi_Platform : StaticBody3D
{
    public CollisionShape3D Shape { get; set; }
    [Export] public float TopMargin = 0.05f;
    [Export] public float DropDuration = 1f;

    private readonly List<CharacterBody3D> _bodies = new();
    private readonly Dictionary<CharacterBody3D, float> _dropTimers = new();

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
        if (Shape == null)
            return;

        float dt = (float)delta;
        float platformTopY = GlobalPosition.Y;
        bool shouldCollide = false;

        foreach (CharacterBody3D body in _bodies)
        {
            if (!GodotObject.IsInstanceValid(body))
                continue;

            if (_dropTimers.TryGetValue(body, out float remaining) && remaining > 0f)
            {
                remaining -= dt;
                if (remaining > 0f)
                {
                    _dropTimers[body] = remaining;
                    continue;
                }

                _dropTimers.Remove(body);
                continue;
            }

            // Trigger drop only when Vinyl is actually standing on THIS platform and presses S
            if (body.IsOnFloor() && Input.IsKeyPressed(Key.S) && IsStandingOnThisPlatform(body))
            {
                _dropTimers[body] = DropDuration;
                continue;
            }

            if (body.Velocity.Y <= 0f && body.GlobalPosition.Y >= platformTopY - TopMargin)
            {
                shouldCollide = true;
                break;
            }
        }

        Shape.Disabled = !shouldCollide;
    }

    private bool IsStandingOnThisPlatform(CharacterBody3D body)
    {
        int slideCount = body.GetSlideCollisionCount();
        for (int i = 0; i < slideCount; i++)
        {
            KinematicCollision3D collision = body.GetSlideCollision(i);
            if (collision != null && collision.GetCollider() == this)
            {
                return true;
            }
        }

        return false;
    }
}
