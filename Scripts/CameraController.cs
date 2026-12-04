using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class CameraController : Camera2D
{
    private Vector2 direction;
    [Export] private float movementSpeed;
    private float zoomLevel = 1;

    public override void _Ready()
    {
        Position = new Vector2(0, 0);
    }
    public override void _Process(double delta)
    {
        Position = Position + (direction * movementSpeed) * movementSpeed * Mathf.Pow(2, -zoomLevel);
    }


    public override void _Input(InputEvent @event)
    {
        direction = new Vector2(0, 0);

        if (Input.IsActionPressed("A"))
        {
            direction = new Vector2(-1, direction.Y);
        }
        else if (Input.IsActionPressed("D"))
        {
            direction = new Vector2(1, direction.Y);
        }

        if (Input.IsActionPressed("S"))
        {
            direction = new Vector2(direction.X, 1);
        }
        else if (Input.IsActionPressed("W"))
        {
            direction = new Vector2(direction.X, -1);
        }

        if (Input.IsActionPressed("Zoom in") && zoomLevel < 2)
        {
            Zoom = Zoom * (float)1.2;
            zoomLevel = Zoom.X;
        }
        else if (Input.IsActionPressed("Zoom out") && zoomLevel > 0.3)
        {
            Zoom = Zoom / (float)1.2;
            zoomLevel = Zoom.X;
        }
    }
}
