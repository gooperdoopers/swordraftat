using Godot;
using System;

public partial class Player : CharacterBody3D
{
    // Speed of the player
    [Export]
    public int Speed {get; set; } = 10;
    // How fast they fall
    [Export]
    public int FallAcceleration {get; set; } = 75;

    private Vector3 _targetVelocity = Vector3.Zero;

    public override void _PhysicsProcess(double delta)
    {
        var direction = Vector3.Zero;

        if (Input.IsActionPressed("right"))
        {
            direction.X += 1.0f;
            GD.Print("Right");
        }
        if (Input.IsActionPressed("left"))
        {
            direction.X -= 1.0f;
            GD.Print("Left");
        }
        if (Input.IsActionPressed("backward"))
        {
            direction.Z += 1.0f;
        }
        if (Input.IsActionPressed("foreward"))
        {
            direction.Z -= 1.0f;
        }

        _targetVelocity.X = direction.X * Speed;
        _targetVelocity.Z = direction.Z * Speed;

        if (!IsOnFloor())
        {
            _targetVelocity.Y -= FallAcceleration * (float)delta;
        }

        Velocity = _targetVelocity;
        MoveAndSlide();
    }
}
