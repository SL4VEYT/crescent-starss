using Godot;
using System;

public partial class Tringi : CharacterBody3D
{
  [Export]  private Area3D _playerDetector;
    [Export] private Marker3D shootingpoint;
    [Export] private float Cooldown = 1.0f;
    private double cooldownTimer;
    private PackedScene bullet = GD.Load<PackedScene>("res://prefabs/platformer/tringi/tringi_bullet.tscn");
    public override void _Ready()
    {
        GD.Print($"Tringi ready: detector={_playerDetector != null}, bulletScene={bullet != null}, currentScene={GetTree().CurrentScene != null}");
    }

   public override void _PhysicsProcess(double delta)
    {
        
        if (cooldownTimer > 0)
            cooldownTimer -= delta;

        if (_playerDetector == null || bullet == null) return;

        Node3D target = _playerDetector.Get("TrackedPlayer").As<Node3D>();
        bool seesPlayer = (bool)_playerDetector.Get("HasPlayerInRange");

        if (seesPlayer && target != null && cooldownTimer <= 0)
        {
            GD.Print($"Tringi shooting at {target.Name} from {(shootingpoint != null ? shootingpoint.GlobalPosition : GlobalPosition)}");
            ShootAt(target);
            cooldownTimer = Cooldown;
        }
       
    }

   private void ShootAt(Node3D target)
{
    Node projectileNode = bullet.Instantiate();
    GetTree().CurrentScene.AddChild(projectileNode);

    if (projectileNode is not TringiBullet shot)
        return;

    Vector3 spawnPos = shootingpoint != null ? shootingpoint.GlobalPosition : GlobalPosition;
    shot.GlobalPosition = spawnPos;

    Vector3 aimPoint = target.GlobalPosition + Vector3.Up * 0.5f;
    shot.LaunchToward(aimPoint);
}
}
