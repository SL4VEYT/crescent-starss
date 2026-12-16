using Godot;
using System.Collections.Generic;
using System;

public partial class JaycesE : Area3D
{
    [Export] public float VelocityScale = 1.5f;
    [Export] public float MinHorizontalBoost = 4f; //minimal speed
    private float DelayTimer = 2.0f; //shit
    private bool DelayActive = true;// to fix
    private readonly HashSet<CharacterBody3D> _boostedCharacters = new();
    [Export] public float BoostMultiplier = 1.5f;
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

   private void OnBodyEntered(Node3D body)
    {
        var prop = body.GetType().GetProperty("SpeedBoostMultiplier");
        if (prop != null && prop.PropertyType == typeof(float) && prop.CanWrite)
        {
            prop.SetValue(body, BoostMultiplier);
        }
    }
private async void Delay()
{
    await ToSignal(GetTree().CreateTimer(2.0), SceneTreeTimer.SignalName.Timeout); //does not work

}
    private void OnBodyExited(Node3D body)
    {
        Delay(); //nope
        var prop = body.GetType().GetProperty("SpeedBoostMultiplier");
        if (prop != null && prop.PropertyType == typeof(float) && prop.CanWrite)
        {
            prop.SetValue(body, 1f);
        }
        
    }

    public override void _PhysicsProcess(double delta)
    {
        // Keep boosting while inside if the character's own script overwrites Velocity every frame
        foreach (CharacterBody3D charBody in _boostedCharacters)
        {
            if (!GodotObject.IsInstanceValid(charBody)) continue;
            ApplyVelocityBoost(charBody);
        }
    }

    private void ApplyVelocityBoost(CharacterBody3D charBody)
    {
        Vector3 v = charBody.Velocity;
        Vector3 horizontal = new Vector3(v.X, 0f, v.Z);

        if (horizontal.LengthSquared() > 0.01f)
        {
            horizontal *= VelocityScale;
        }
        else
        {
            Vector3 forward = -GlobalTransform.Basis.Z;
            forward.Y = 0f;
            horizontal = forward.Normalized() * MinHorizontalBoost;
        }

        charBody.Velocity = new Vector3(horizontal.X, v.Y, horizontal.Z);
    }
    
}
