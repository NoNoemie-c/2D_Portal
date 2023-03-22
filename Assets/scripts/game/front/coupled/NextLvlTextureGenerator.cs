using UnityEngine;
using portalBan;
using System.Collections.Generic;

public static class NextLvlTextureGenerator
{
    public static Texture2D Make(ref Tile?[,] grid, ref UnderTile[,] under, int resolution, int lineWidth)
    {
        int w = grid.GetLength(0), h = grid.GetLength(1);

        int texw = w * resolution, texh = h * resolution;
        var tex = new Texture2D(texw, texh, TextureFormat.RGBA32, false);
        
        foreach (var x in ..grid.GetLength(0))
            foreach (var y in ..grid.GetLength(1))
            {
                var T = grid[x, y];

                if (!T.HasValue) 
                    continue; // leave pixels transparent

                var t = T.Value;

                // draw da tile
            }
                
        return tex;

        void drawBorder(List<Vector2Int> nodes)
        {
            // the zero case
            for (int i = 1; i < nodes.Count; i++)
            {
                
            }
            // the last
        }      

        int getQuadrant(Vector2Int p, Vector2Int a, Vector2Int b)
        {
            var pa = a-p;
            var pb = b-p;
            if (pa.x == 0)
            { 
                if (pa.y < 0)
                    return pb.x > 0 ? 3 : 2;
                else
                    return pb.x > 0 ? 0 : 1;
            }
            else
            {
                if (pa.x < 0)
                    return pb.y > 0 ? 1 : 2;
                else
                    return pb.y > 0 ? 0 : 3;
            }

        }

        void drawLine(Vector2Int a, Vector2Int b, int rad, int width) // parameter : direction
        {
            if (a.x == b.x)
                tex.SetPixels(a.x, rad + a.y, width, b.y - a.y -2*rad, new []{Color.black});
            else
                tex.SetPixels(rad + a.x, a.y, b.x - a.x -2*rad, width, new []{Color.black});
        }        

        void drawCorner(Vector2Int pos, int quadrant, int rad, int width)
        {
            int xsign = quadrant switch {
                0 or 3 => 1,
                _ => -1
            }, ysign = quadrant switch {
                0 or 1 => 1,
                _ => -1
            };

            int xpos = pos.x + quadrant switch {
                0 or 3 => resolution,
                _ => 0
            }, ypos = pos.y + quadrant switch {
                2 or 3 => resolution,
                _ => 0
            };

            var conversion = rad*Mathf.PI/2;
            foreach (var t in ..rad)
            {
                var theta = t/conversion;
                int x = (int) Mathf.Cos(theta) * rad * xsign;
                int y = (int) Mathf.Sin(theta) * rad * ysign;

                foreach (int i in ..width)
                {
                    var ratio = i/(float)width;
                    tex.SetPixel( 
                        xpos + x + (int) (x * ratio),
                        ypos + y + (int) (y * ratio), 
                        Color.black);
                }
            }
        }
    }
} 