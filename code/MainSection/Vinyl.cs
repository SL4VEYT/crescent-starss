using Godot;
using System;
using System.Collections.Generic;

public partial class Vinyl : CharacterBody3D
{
    [Export] public Sprite3D sprite;
    [Export] public AnimationPlayer animPlayer;

    [ExportGroup("Movement Settings")]
	[Export] public float Speed = 5.0f;
	[Export] public float JumpVelocity = 4.5f;

    [ExportGroup("Jump Thingies")]
    [Export] public float CoyoteTime = 0.15f;    
    [Export] public float JumpBufferTime = 0.15f;
    public float SpeedBoostMultiplier { get; set; } = 1f;
    private CombatManager combatManager;
    private float coyoteTimer = 0.0f;
    private float jumpBufferTimer = 0.0f;
    private readonly List<Node3D> _colliders = new();
        public override void _Ready()
    {

        combatManager = GetNode<CombatManager>("CombatManager");
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }
    private void FindColliders(Node root)
{
    foreach (Node n in root.GetChildren())
    {
        if (n is CollisionShape3D or Area3D)
            _colliders.Add((Node3D)n);
        FindColliders(n);
    }
}

private void FlipColliders(bool left)
{
    float s = left ? -1f : 1f;
    foreach (Node3D c in _colliders)
        c.Position = new Vector3(Mathf.Abs(c.Position.X) * s, c.Position.Y, c.Position.Z);
}
	    public override void _PhysicsProcess(double delta)  //here it starts
	{
		Vector3 velocity = Velocity;
        velocity.Z = 0f;
        float fDelta = (float)delta; //?????

        if (IsOnFloor())
        {
            coyoteTimer = CoyoteTime; //reset to set variable
        }
        else
        {
            coyoteTimer -= fDelta;
            velocity += GetGravity() * fDelta;
        }

        if (Input.IsActionJustPressed("ui_accept")) //if jump pressed
        {
            jumpBufferTimer = JumpBufferTime; 
        }
        else
        {
            jumpBufferTimer -= fDelta; 
        }


        if (jumpBufferTimer > 0.0f && coyoteTimer > 0.0f)
        {
            velocity.Y = JumpVelocity;
            coyoteTimer = 0.0f; //anti-doublejump
            jumpBufferTimer = 0.0f;
        }

        float direction = Input.GetAxis("ui_left", "ui_right");

        if (direction != 0f)
        {
            velocity.X = direction * Speed * SpeedBoostMultiplier;
            if (animPlayer != null)
            {
                animPlayer.Play("run_old"); 
            }
        }
		
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0f, Speed); //no clue
            if (animPlayer != null)
            {
                animPlayer.Play("RESET"); 
            }
        }

        

    Velocity = velocity;
        if (direction < 0f)
    {
            sprite.FlipH = true; // Face left
            FlipColliders(true);
    }
        else if (direction > 0f)
    {
            sprite.FlipH = false; // Face right
            FlipColliders(false);
    }
    

MoveAndSlide();
}
public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("Attack")) 
        {
            combatManager.ExecuteAttack(); //calls a function from CombatManaager
        }
    }
    
}
