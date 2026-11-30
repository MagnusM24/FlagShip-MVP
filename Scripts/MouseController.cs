using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;
using static Godot.TextServer;

public partial class MouseController : Node2D
{
    [Export] private Robot robot;
    [Export] private GridPathFinder gridPathFinder;
    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed("Left click"))
        {
            robot.MoveTo(GetGlobalMousePosition());
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        gridPathFinder.ShowPath(robot.GlobalPosition, GetGlobalMousePosition());
    }
}
