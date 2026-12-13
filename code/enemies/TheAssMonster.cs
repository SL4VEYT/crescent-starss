using Godot;
using System;

public partial class TheAssMonster : CharacterBody3D
{
[Export] public AnimatedSprite3D Sprite { get; set; }
[Export] public float DeadzoneAngleDeg = 6f; // Prevents rapid flickering near boundaries
private Camera3D Camera;
[Export] public NodePath CameraPathInPlayer { get; set; } = "Camera3D";

private bool _isActivated;

public NavigationAgent3D Agent;
[Export] public Node3D[] PatrolPoints;
[Export] public float Speed = 4.0f;
[Export] public float SpeedUp = 12.0f;
[Export] public float TurnSpeed = 5.0f;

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
    private int PatrolIndex;
public override void _Ready()
    {
        Node player = GetTree().GetFirstNodeInGroup("player");
        if (player != null)
        {
            Camera = player.GetNodeOrNull<Camera3D>(CameraPathInPlayer);
        }
        Agent ??= GetNodeOrNull<NavigationAgent3D>("NavigationAgent3D");
        SetNextTarget();
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        UpdateEightWayAnimation();

        if (Agent == null || PatrolPoints == null || PatrolPoints.Length == 0)
            return;

        if (NavigationServer3D.MapGetIterationId(Agent.GetNavigationMap()) == 0)
            return;

        if (Agent.IsNavigationFinished())
        {
            PatrolIndex = (PatrolIndex + 1) % PatrolPoints.Length;
            SetNextTarget();
        }

        Vector3 nextPos = Agent.GetNextPathPosition();
        Vector3 flatDir = nextPos - GlobalPosition; //to be changed
        flatDir.Y = 0f;

        if (flatDir.LengthSquared() < 0.0001f && !Agent.IsNavigationFinished())
{
    flatDir = Agent.TargetPosition - GlobalPosition;
    flatDir.Y = 0f;
}

if (flatDir.LengthSquared() > 0.04f)
{
    flatDir = flatDir.Normalized();

    float targetYaw = Mathf.Atan2(-flatDir.X, -flatDir.Z);
    Vector3 rot = Rotation;
    rot.Y = Mathf.LerpAngle(rot.Y, targetYaw, TurnSpeed * dt);
    Rotation = rot;
}
else
{
    flatDir = Vector3.Zero;
}

Vector3 vel = Velocity;
vel.X = Mathf.MoveToward(vel.X, flatDir.X * Speed, SpeedUp * dt);
vel.Z = Mathf.MoveToward(vel.Z, flatDir.Z * Speed, SpeedUp * dt);

if (!IsOnFloor())
    vel += GetGravity() * dt;

Velocity = vel;
MoveAndSlide();
    }

    private void SetNextTarget()
    {
       if (PatrolPoints == null || PatrolPoints.Length == 0)
            return;

        Node3D point = PatrolPoints[PatrolIndex];
        if (point != null && GodotObject.IsInstanceValid(point))
            Agent.TargetPosition = point.GlobalPosition;
    }
    
private void UpdateEightWayAnimation()
{
    if (Sprite == null || Camera == null)
        return;

    Vector3 toCam = Camera.GlobalPosition - GlobalPosition;
    toCam.Y = 0f;
    if (toCam.LengthSquared() < 0.0001f)
        return;
    toCam = toCam.Normalized();

    Vector3 enemyFwd = -GlobalTransform.Basis.Z;
    enemyFwd.Y = 0f;
    if (enemyFwd.LengthSquared() < 0.0001f)
        return;
    enemyFwd = enemyFwd.Normalized();

   float angle = enemyFwd.SignedAngleTo(toCam, Vector3.Up);
angle = Mathf.PosMod(-angle, Mathf.Tau);

    float sliceSize = Mathf.Tau / 8f;
    float shifted = angle + (sliceSize * 0.5f);
    int index = Mathf.FloorToInt((shifted % Mathf.Tau) / sliceSize) % 8;

    if (index != _currentIndex)
    {
        if (_currentIndex != -1 && IsWithinDeadzone(angle, index))
            return; // Now only exits UpdateEightWayAnimation(), NOT _PhysicsProcess!

        _currentIndex = index;
        string animName = Directions[index];

        if (Sprite.Animation != animName || !Sprite.IsPlaying())
            Sprite.Play(animName);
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
