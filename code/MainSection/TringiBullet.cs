using Godot;
using System;

public partial class TringiBullet : RigidBody3D
{
  private static readonly StringName PlayerGroup = "player";
    private static readonly StringName GroundGroup = "ground";
    private static readonly StringName EnemyGroup = "enemy";
private Vector3 _desiredVelocity = Vector3.Zero;
private bool _hasLaunchVelocity;
    [Export] public float Speed = 15.0f;
    [Export] public int currentDamage;
    [Export] public float EnemyDamageSpeedThreshold = 10.0f;

    private bool _launched;

    public override void _Ready()
{
    ContactMonitor = true;
    MaxContactsReported = Math.Max(MaxContactsReported, 4);
    BodyEntered += OnBodyEntered;

    LinearVelocity = Vector3.Zero;
    AngularVelocity = Vector3.Zero;
    Sleeping = false;
}

   public override void _IntegrateForces(PhysicsDirectBodyState3D state)
{
    ConstantForce = Vector3.Zero;
    ConstantTorque = Vector3.Zero;

    if (_hasLaunchVelocity)
    {
        state.LinearVelocity = _desiredVelocity;
        state.AngularVelocity = Vector3.Zero;
        _hasLaunchVelocity = false;
    }
}

    private void OnBodyEntered(Node body)
    {
        if (body == null)
            return;

        if (body.IsInGroup(PlayerGroup) || body.IsInGroup(GroundGroup))
        {
            // Hook player/ground damage or hit reaction here before freeing
            QueueFree();
            return;
        }

        if (body.IsInGroup(EnemyGroup) && LinearVelocity.Length() >= EnemyDamageSpeedThreshold)
        {
            // Hook enemy damage here before freeing
            QueueFree();
        }
    }

    public void LaunchToward(Vector3 aimPoint)
{
    Vector3 dir = aimPoint - GlobalPosition;
    if (dir.LengthSquared() < 0.0001f)
        dir = -GlobalTransform.Basis.Z;

    _desiredVelocity = dir.Normalized() * Speed;
    _hasLaunchVelocity = true;

    if (GlobalPosition.DistanceSquaredTo(aimPoint) > 0.0001f)
        LookAt(aimPoint, Vector3.Up);
}
}
