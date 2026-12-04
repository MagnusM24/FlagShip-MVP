using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using static Godot.TextServer;

public partial class MouseController : Node2D
{
    /*
     *  This class controls the mouse pointer, basically the player input. To do this
     *  it controls the context menu
     */
    [Export] private RobotMovement robot;
    [Export] private GridPathFinder gridPathFinder;
    [Export] private VBoxContainer contextMenu;
    private RobotState robotState;

    public void _on_robot_input_event()
    {
        GD.Print("This works");
    }
    public override void _Ready()
    {
        contextMenu.Visible = false;
    }
    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed("Right click"))
        {
            contextMenu.Visible = !contextMenu.Visible;
            contextMenu.GetParent<Control>().Position = GetGlobalMousePosition();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        robotState = robot.GetState();
        if (robotState.isMoving)
        {
            gridPathFinder.ShowPathFind(robotState.movePath); //If robot is moving show its path
        }
        else if (!robotState.isMoving && contextMenu.Visible == false) 
        {
            List<Vector2> path = gridPathFinder.GetPath(robot.GlobalPosition, GetGlobalMousePosition());
            gridPathFinder.ShowPathFind(path); //Otherwise get path from mouse
        }
        else if (!robotState.isMoving && contextMenu.Visible == true)
        {
            List<Vector2> path = gridPathFinder.GetPath(robot.GlobalPosition, contextMenu.GetParent<Control>().Position);
            gridPathFinder.ShowPathFind(path); //Otherwise get path from mouse
        }
    }

    private void _on_move_to_button_pressed()
    {
        robot.MoveTo(contextMenu.GetParent<Control>().Position);
        contextMenu.Visible = false;
    }

    private void _on_cancel_button_pressed()
    {
        contextMenu.Visible = false;
    }
}
