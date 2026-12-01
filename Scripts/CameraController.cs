using Godot;
using System;

public partial class CameraController : Camera2D
{
    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionPressed("A"))
        {
            Position.X += 50
        }
    }
}
