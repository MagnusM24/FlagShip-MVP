using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class CameraController : Camera2D
{
    private Vector2 direction;
    [Export] private float movementSpeed;
    private float zoomLevel;
    public override void _Process(double delta)
    {
        Position = Position + (direction * movementSpeed) * movementSpeed * Mathf.Pow(2, -zoomLevel);
        GD.Print(zoomLevel);
    }


    public override void _Input(InputEvent @event)
    {
        //GD.Print("Something is happening inside cameracontroller");
        if (Input.IsActionPressed("A"))
        {
            direction = new Vector2(-1, 0);
        }
        else if (Input.IsActionPressed("S"))
        {
            direction = new Vector2(0, 1);
        }
        else if (Input.IsActionPressed("D"))
        {
            direction = new Vector2(1, 0);
        }
        else if (Input.IsActionPressed("W"))
        {
            direction = new Vector2(0, -1);
        }
        else if (Input.IsActionPressed("Zoom in") && zoomLevel < 2)
        {
            Zoom = Zoom * (float)1.2;
            zoomLevel = Zoom.X;
        }
        else if (Input.IsActionPressed("Zoom out") && zoomLevel > 0.3)
        {
            Zoom = Zoom / (float)1.2;
            zoomLevel = Zoom.X;
        }
        else
        {
            direction = new Vector2(0, 0);
        }
    }
}
