using System.Collections.Generic;
using UnityEngine;

public static class LineOfSight
{
    public static List<Point> SuperCoverLine(Vector2 p0, Vector2 p1, int range)
    {
        int dx = (int)(p1.x - p0.x); //Calculating horizontal distance between points
        int dy = (int)(p1.y - p0.y); //Calculating vertical distance between points
        int nx = Mathf.Abs(dx); //Absolute value of dx; horizontal limit
        int ny = Mathf.Abs(dy); //Absolute value of dy; vertical limit
        int signX = dx > 0 ? 1 : -1; //If dx is positive, line is 1; otherwise -1 (for direction)
        int signY = dy > 0 ? 1 : -1; //If dy is positive, line is 1; otherwise -1 

        Vector2 p = new Vector2(p0.x, p0.y); //Start point
        List<Point> points = new List<Point> { new Point(new Vector2(p.x, p.y)) };

        int ix = 0; //How many horizontal steps have been taken
        int iy = 0; //How many vertical steps have been taken

        while (ix < nx || iy < ny)
        {
            int decision = (1 + 2 * ix) * ny - (1 + 2 * iy) * nx;
            //(1 + 2 * ix) * ny: represents horizontal progress
            //(1 + 2 * iy) * nx: represents vertical progress
            if (decision == 0)
            {
                // Take diagonal step
                p.x += signX;
                p.y += signY;
                ix++;
                iy++;
            }
            else if (decision < 0)
            {
                // Next step is horizontal
                p.x += signX;
                ix++;
            }
            else
            {
                // Next step is vertical
                p.y += signY;
                iy++;
            }
            Point newP = new Point(new Vector2(p.x, p.y));
            if(ix + iy > range) { newP.pastRange = true; } //DIAMOND SHAPE
            if (Mathf.Sqrt(Mathf.Pow(ix, 2) + Mathf.Pow(iy, 2)) > range) { newP.pastRange = true; }
            points.Add(newP);
        }
        return points;
    }
}
public class Point
{
    public Vector2 pos;
    public bool pastRange;
    public Point(Vector2 point)
    {
        pos = point; 
    }
 }
