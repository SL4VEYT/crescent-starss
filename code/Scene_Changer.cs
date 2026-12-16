using Godot;
using System;

public partial class Scene_Changer : Area3D
{
	[Export(PropertyHint.File, "*.tscn")] public string TargetScenePath; 
    [Export] bool ISmoving;
    [Export] public float Accel = 10f;
    float _speed;
    public bool aggroed = false;
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }
    public override void _PhysicsProcess(double delta)
    {
        if(aggroed == true && ISmoving == true)

        {
        _speed += Accel * (float)delta;
        Position += Vector3.Left * _speed * (float)delta;
        }
    }
	private void OnBodyEntered(Node3D body)
    {

    if (body.IsInGroup("player"))
    {
        Error result = GetTree().ChangeSceneToFile("res://leveldesign/horrorsegment.tscn");
	}

    }

}
