using Godot;
using System;
using System.Collections.Generic;

public partial class RobotState : Node
{
	public bool isMoving;
	public Vector2 position;
	public List<Vector2> movePath;
	public int movePathIndex;
}
