using Godot;
using System;

public partial class TheAssMonster : CharacterBody3D
{
[Export] public AnimatedSprite3D Sprite { get; set; }
    [Export] public float DeadzoneAngleDeg = 6f; // Prevents rapid flickering near boundaries
private Camera3D Camera;
[Export] public NodePath CameraPathInPlayer { get; set; } = "Camera3D";
    private static readonly string[] Directions =
    {
        "Front",
        "Front-Right",
        "Right",
        "Back-Right",
        "Back",
        "Back-Left",
        "Left",
        "Front-Left"
    };
    private int _currentIndex = -1;
public override void _Ready()
    {
        Node player = GetTree().GetFirstNodeInGroup("player");
        if (player != null)
        {
            Camera = player.GetNodeOrNull<Camera3D>(CameraPathInPlayer);
        }
    }

    public override void _Process(double delta)
    {
        if (Sprite == null || Camera == null) return;

        Vector3 camForward = Camera.GlobalTransform.Basis.Z;
        camForward.Y = 0f;

        if (camForward.LengthSquared() < 0.0001f) return;

        camForward = camForward.Normalized();

        float angle = Mathf.Atan2(-camForward.X, camForward.Z);
        if (angle < 0f)
        {
            angle += Mathf.Tau;
        }

        float sliceSize = Mathf.Tau / 8f; // 45 degrees in radians
        float shifted = angle + (sliceSize * 0.5f);
        int index = Mathf.FloorToInt((shifted % Mathf.Tau) / sliceSize);

        if (index != _currentIndex)
        {
            // Optional hysteresis so standing right on a 22.5° border doesn't jitter
            if (_currentIndex != -1 && IsWithinDeadzone(angle, index))
            {
                return;
            }

            _currentIndex = index;
            string animName = Directions[index];

            if (Sprite.Animation != animName || !Sprite.IsPlaying())
            {
                Sprite.Play(animName);
            }
        }
    }

    private bool IsWithinDeadzone(float angle, int candidateIndex)
    {
        float sliceSize = Mathf.Tau / 8f;
        float boundary = candidateIndex * sliceSize - (sliceSize * 0.5f);
        float diff = Mathf.Abs(Mathf.Wrap(angle - boundary, -Mathf.Pi, Mathf.Pi));
        return diff < Mathf.DegToRad(DeadzoneAngleDeg);
    }

}
