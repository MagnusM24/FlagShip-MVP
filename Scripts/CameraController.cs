using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class CameraController : Camera2D
{
    private Vector2 direction;
    [Export] private float movementSpeed;
    public override void _Process(double delta)
    {
        Position = Position + (direction * movementSpeed) * movementSpeed;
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
        else
        {
            direction = new Vector2(0, 0);
        }
    }
}
