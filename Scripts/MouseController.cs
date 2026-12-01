using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using static Godot.TextServer;

public partial class MouseController : Node2D
{
    [Export] private RobotMovement robot;
    [Export] private GridPathFinder gridPathFinder;
    private RobotState robotState;

    public void _on_robot_input_event()
    {
        GD.Print("This works");
    }
    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed("Left click"))
        {
            robot.MoveTo(GetGlobalMousePosition());
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        robotState = robot.GetState();
        if (robotState.isMoving)
        {
            gridPathFinder.ShowPathFind(robotState.movePath); //If robot is moving show its path
        }
        else
        {
            List<Vector2> path = gridPathFinder.GetPath(robot.GlobalPosition, GetGlobalMousePosition());
            gridPathFinder.ShowPathFind(path); //Otherwise get path from mouse
        }        
    }
}
