using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public partial class Robot : CharacterBody2D
{
	[Export] private float moveSpeed = 100;
	private Vector2 direction;
	private List<Vector2> movePath;
	private int movePathIndex; // The index of the point of the movePath it is on, or leaving
    private Vector2 lastCell;


	//States
	private bool isMoving = false;
	public override void _Ready()
	{
		movePath = new List<Vector2>();
		movePathIndex = 0;
		GD.Print(MapManager.Instance.PositionToGridPosition(GlobalPosition));
        lastCell = new Vector2(0, 0);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (isMoving)
        {
            Move();
        }

    }

    public void MoveTo(Vector2 destination)
    {
        if (isMoving) //Cancel where we were and teleport to were we used to be
        { 
            GlobalPosition = movePath[movePathIndex];
        }

		movePathIndex = 0;
		movePath.Clear();

        foreach (Vector2 coord in MapManager.Instance.GetPath(GlobalPosition, destination)) //Getting the list from gridpathfinder so it is not passed by value
        {
            movePath.Add(coord);
        }

        if (movePath.Count > 1) //If the robot isn't just staying in the same place
        {
            isMoving = true;
        }
        else
        {
            GD.Print("Could not find path for robot");
        }
	}


	private void Move()
	{
        if (movePathIndex + 1 > movePath.Count - 1) // if it has got to the end of the path
        {
            movePathIndex = 0;
            movePath.Clear();
            isMoving = false;
        }
        else
        {

            if (movePath[movePathIndex].X < movePath[movePathIndex + 1].X) //Figuring out direction to travel in
            {
                direction = new Vector2(1, 0);
            }
            else if (movePath[movePathIndex].X > movePath[movePathIndex + 1].X)
            {
                direction = new Vector2(-1, 0);
            }
            else if (movePath[movePathIndex].Y < movePath[movePathIndex + 1].Y)
            {
                direction = new Vector2(0, 1);
            }
            else if (movePath[movePathIndex].Y > movePath[movePathIndex + 1].Y)
            {
                direction = new Vector2(0, -1);
            }

            Velocity = direction.Normalized() * moveSpeed;

            MoveAndSlide();

            float distanceToNextPoint = GlobalPosition.DistanceTo(movePath[movePathIndex + 1]);

            if (distanceToNextPoint < moveSpeed / 50) // When it gets  close enough to the next tile, teleport to it and increase movePathIndex
            {
                //GD.Print("MovePathSize: " + movePath.Count + " Velocity: " + Velocity + " Position: "
                    // + MapManager.Instance.PositionToGridPosition(Position) + " Target: " + MapManager.Instance.PositionToGridPosition(movePath[movePathIndex + 1]) + " movePathIndex: " + movePathIndex);
                GlobalPosition = movePath[movePathIndex + 1];
                movePathIndex++;
            }
        }
    }

    public RobotState GetState()
    {
        RobotState robotState = new RobotState();
        robotState.isMoving = isMoving;
        robotState.position = GlobalPosition;
        robotState.movePath = movePath;
        robotState.movePathIndex = movePathIndex;

        return robotState;
    }
}