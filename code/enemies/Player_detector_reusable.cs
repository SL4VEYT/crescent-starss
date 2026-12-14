using Godot;
using System;

public partial class Player_detector_reusable : Area3D
{
    [Export] public string PlayerGroup = "player";

    public bool HasPlayerInRange { get; private set; }
    public bool HasDetectedPlayer { get; private set; }
    public Vector3? CurrentPlayerPosition { get; private set; }
    public Vector3 LastKnownPlayerPosition { get; private set; }
    public Node3D TrackedPlayer { get; private set; }

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (TrackedPlayer == null)
            return;

        if (!GodotObject.IsInstanceValid(TrackedPlayer) || !TrackedPlayer.IsInsideTree())
        {
            TrackedPlayer = null;
            CurrentPlayerPosition = null;
            HasPlayerInRange = false;
            return;
        }

        Vector3 pos = TrackedPlayer.GlobalPosition;
        CurrentPlayerPosition = pos;
        LastKnownPlayerPosition = pos;
        HasDetectedPlayer = true;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (TrackedPlayer != null || !IsPlayer(body))
            return;

        TrackedPlayer = body;
        HasPlayerInRange = true;
        HasDetectedPlayer = true;

        Vector3 pos = body.GlobalPosition;
        CurrentPlayerPosition = pos;
        LastKnownPlayerPosition = pos;
    }

    private void OnBodyExited(Node3D body)
    {
        if (body != TrackedPlayer)
            return;

        if (GodotObject.IsInstanceValid(body))
        {
            LastKnownPlayerPosition = body.GlobalPosition;
        }

        TrackedPlayer = null;
        CurrentPlayerPosition = null;
        HasPlayerInRange = false;
    }

    private bool IsPlayer(Node3D body)
    {
        return body != null && !string.IsNullOrEmpty(PlayerGroup) && body.IsInGroup(PlayerGroup);
    }
}
