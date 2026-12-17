using Godot;
using System;

public partial class Small_Obj_Pickup : Area2D
{
    [Export] public float Yoffset { get; set; } = 0f;
    [Export] public Marker2D middle;
    [Export] private Marker2D bottomMarker;
    [Export] public Area2D FloorArea { get; set; }

    [Export] public float SwingFromCursorSpeed { get; set; } = 0.018f;
    [Export] public float SpringStiffness { get; set; } = 45f;
    [Export] public float SwingDamping { get; set; } = 7f;
    [Export] public float MaxSwingAngle { get; set; } = 0.45f;
[Export] public float PickupSpeed { get; set; } = 18f;
    private bool isHeld = false;
    private bool? _wasRightOfCenter = null;
    private Vector2 _lastMousePos;
    private float _angularVelocity = 0f;
    private bool isSmoothingPickup = false;
    private int originalZIndex = 0;

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        if (@event is InputEventMouseButton mouseButton &&
            mouseButton.ButtonIndex == MouseButton.Left)
        {
            if (mouseButton.Pressed)
            {
                isHeld = true;
                isSmoothingPickup = true;
                _lastMousePos = GetGlobalMousePosition();
                _angularVelocity = 0f;
                _wasRightOfCenter = middle != null
                    ? GlobalPosition.X >= middle.GlobalPosition.X
                    : null;
                    ZIndex = 4096;
                GetViewport().SetInputAsHandled();
            }
            else if (isHeld && IsMarkerOverFloor())
            {
                isHeld = false;
                isSmoothingPickup = false;
                _wasRightOfCenter = null;
                _angularVelocity = 0f;
                Rotation = 0f;
                ZIndex = originalZIndex;
                GetViewport().SetInputAsHandled();
            }
        }
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (isHeld)
        {
            Vector2 mousePos = GetGlobalMousePosition();
            float deltaX = mousePos.X - _lastMousePos.X;
            _lastMousePos = mousePos;

            float safeDt = Mathf.Max(dt, 0.0001f);
            float cursorVelX = deltaX / safeDt;

            _angularVelocity += cursorVelX * SwingFromCursorSpeed * dt; //here you reverse swing direction
            float angularAccel = -SpringStiffness * Rotation;
            _angularVelocity += angularAccel * dt;
            _angularVelocity *= Mathf.Exp(-SwingDamping * dt);

            Rotation = Mathf.Clamp(Rotation + _angularVelocity * dt, -MaxSwingAngle, MaxSwingAngle);

            Vector2 grabOffset = new Vector2(0f, Yoffset).Rotated(Rotation);
            Vector2 targetPosition = mousePos - grabOffset;

            if (isSmoothingPickup)
            {
                float alpha = 1f - Mathf.Exp(-PickupSpeed * dt);
                GlobalPosition = GlobalPosition.Lerp(targetPosition, alpha);
                if (GlobalPosition.DistanceTo(targetPosition) < 0.5f)
                {
                    GlobalPosition = targetPosition;
                    isSmoothingPickup = false;
                }
            }
            else
            {
                GlobalPosition = targetPosition;
            }

            CheckCenterCrossing();
        }
       
    }

    private void CheckCenterCrossing()
    {
        if (middle == null)
        {
            return;
        }

        bool isRightOfCenter = GlobalPosition.X >= middle.GlobalPosition.X;
        if (_wasRightOfCenter.HasValue && isRightOfCenter != _wasRightOfCenter.Value)
        {
            Scale = new Vector2(-Scale.X, Scale.Y);
        }

        _wasRightOfCenter = isRightOfCenter;
    }

    private bool IsMarkerOverFloor()
    {
        if (bottomMarker == null)
        {
            return false;
        }

        var query = new PhysicsPointQueryParameters2D
        {
            Position = bottomMarker.GlobalPosition,
            CollideWithAreas = true,
            CollideWithBodies = false
        };

        var results = GetWorld2D().DirectSpaceState.IntersectPoint(query);
        foreach (var hit in results)
        {
            var collider = hit["collider"].As<GodotObject>();
            if (FloorArea != null)
            {
                if (collider == FloorArea)
                {
                    return true;
                }
            }
            else if (collider is Area2D area && area != this)
            {
                return true;
            }
        }

        return false;
    }
}
