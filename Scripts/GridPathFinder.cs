using Godot;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices.JavaScript;
using System.Threading;

public partial class GridPathFinder : Node
{
	private AStarGrid2D _star2;
	private MapManager mapManager;
	private int scale;
	private bool isSetUp = false;
	[Export] private TileMapLayer groundTileMap;
	[Export] private TileMapLayer selectionTileMap;
	private List<Vector2> showPath;
	private List<Vector2> currentPath;
	private Vector2[] currentPathFromAStar;
	private Rect2 mapArea; //The _star Region converted to map coordinates
	private void SetUp()
	{
		scale = MapManager.Instance.GetScale();
		_star2 = new AStarGrid2D();
		_star2.Region = groundTileMap.GetUsedRect();
		_star2.CellSize = new Vector2I(135, 135);
		_star2.DefaultComputeHeuristic = AStarGrid2D.Heuristic.Manhattan;
		_star2.DiagonalMode = AStarGrid2D.DiagonalModeEnum.Never;
		_star2.Offset = new Vector2(scale / 2, scale / 2);
		_star2.Update();
		showPath = new List<Vector2>();
		currentPath = new List<Vector2>();
        mapArea = new Rect2(_star2.Region.Position.X * scale, _star2.Region.Position.Y * scale, _star2.Region.Size * scale);
    }

	private void UpdateObstacles() //Updates the astar on obstacles on the map to avoid
	{
		foreach(Vector2I cell in groundTileMap.GetUsedCells())
		{
			if (groundTileMap.GetCellTileData(cell).GetCustomData("is_solid").AsBool())
			{
				_star2.SetPointSolid(cell, true);
			}
			else
			{
				_star2.SetPointSolid(cell, false);
			}
		}

		_star2.Update();
	}

	public List<Vector2> GetPath(Vector2 start, Vector2 end)
	{
        if (!isSetUp) //Set up the astargrid if it has not been set up already
        {
            SetUp();
            isSetUp = true;
        }


        currentPathFromAStar = null; //Clear previous paths
        currentPath.Clear();

        if (!(mapArea.HasPoint(start) && mapArea.HasPoint(end))) //If the start is out of bounds
        {
			return currentPath;
        }

        UpdateObstacles(); //Update pathfinder for obstacles

		try //Try get a path
		{
			currentPathFromAStar = _star2.GetPointPath(groundTileMap.LocalToMap(start), groundTileMap.LocalToMap(end));
		}
		catch { }

        if (!currentPathFromAStar.IsEmpty()) //if it found a path
        {
            foreach (Vector2 point in currentPathFromAStar) //Add point to path and set cell
            {
                currentPath.Add(point);
            }
        }

		return currentPath;
    }

	public void ShowPathFind(List<Vector2> newPath)
	{
		if (isSetUp)
		{
            foreach (Vector2 cell in showPath) //Clear all the tiles in the previous showpath
            {
                selectionTileMap.SetCell(selectionTileMap.LocalToMap(cell), 0, new Vector2I(1, 2));
            }

			showPath.Clear();

            foreach (Vector2 cell in showPath) //Add tiles to showpath
            {
                selectionTileMap.SetCell(selectionTileMap.LocalToMap(cell), 0, new Vector2I(0, 1));
				showPath.Add(cell);
            }
        }
    }
}
