using System;
using System.Collections.Generic;
using UnityEngine;

public class NPCFOV : MonoBehaviour
{
    [SerializeField] NPCEntity Brain;
    public List<Vector2> visibleTiles = new List<Vector2>();
    public List<Entity> trackedTargets = new List<Entity>();
    public Action<Entity> OnLostTarget;

    public List<Vector2> ProcessFov()
    {
        visibleTiles.Clear();
        int radius = Brain.Stats.baseVisionRadius;
        Vector2 start = Brain.position;
        FloorGenerator generator = FloorGenerator.Instance;

        for (var q = 0; q < 4; q++)
        {
            Quadrant quadrant = new Quadrant((Cardinal)q, start);
            void Scan(Row row)
            {
                if (row.depth > radius) { return; }
                Vector2 prevTile = Vector2.zero;
                foreach (Vector2 point in row.Tiles())
                {
                    if (IsWall(point) || IsSymmetric(row, point))
                        MarkVisible(point);
                    if (prevTile != Vector2.zero)
                    {
                        if (IsWall(prevTile) && IsFloor(point))
                            row.startSlope = Slope(point);
                        if (IsFloor(prevTile) && IsWall(point))
                        {
                            Row nextRow = row.Next();
                            nextRow.endSlope = Slope(point);
                            Scan(nextRow);
                        }
                    }
                    prevTile = point;
                }
                if (prevTile != Vector2.zero)
                {
                    if (IsFloor(prevTile))
                        Scan(row.Next());
                }
                return;
            }


            bool IsWall(Vector2 point)
            {
                TTile tile = generator.AllTiles[quadrant.Transform(point)];
                if (tile == null) return false;
                else
                    return tile is WallTile;
            }

            bool IsFloor(Vector2 point)
            {
                TTile tile = generator.AllTiles[quadrant.Transform(point)];
                if (tile == null) return false;
                else
                    return tile is FloorTile;
            }
            void MarkVisible(Vector2 tile)
            {
                Vector2 point = quadrant.Transform(tile);
                int manhattan = Mathf.Abs((int)point.x - (int)start.x) + Mathf.Abs((int)point.y - (int)start.y); //(2 - 0) + (2 - 0) = 4
                if (manhattan > radius)
                    return;
                if (!visibleTiles.Contains(point))
                    visibleTiles.Add(point);
            }
            float Slope(Vector2 tile)
            {
                int row = (int)tile.x;
                int col = (int)tile.y;
                return ((col - .5f) / row);
            }
            bool IsSymmetric(Row row, Vector2 tile)
            {
                int rowDepth = (int)tile.x;
                int col = (int)tile.y;
                return (col >= rowDepth * row.startSlope && col <= row.depth * row.endSlope);
            }

            Row firstRow = new Row(1, -1, 1);
            Scan(firstRow);
        }
        return visibleTiles;
    }
}
