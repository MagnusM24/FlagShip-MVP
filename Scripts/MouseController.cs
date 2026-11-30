using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;
using static Godot.TextServer;

public partial class MouseController : Node2D
{
    [Export] private Robot robot;
    [Export] private GridPathFinder gridPathFinder;
    private RobotState robotState;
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
            gridPathFinder.ShowPathFind(gridPathFinder.GetPath(robot.GlobalPosition, GetGlobalMousePosition())); //Otherwise get path from mouse
        }        
    }
}
