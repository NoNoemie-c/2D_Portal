using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using portalBan;

public static class LvlTextureGenerator
{
    public static Texture2D Make(ref Tile?[,] grid, out bool[,] mask, int resolution, int lineWidth)
    {
        int w = grid.GetLength(0), h = grid.GetLength(1);
        mask = new bool[w, h]; // all are false

        int texw = w * resolution, texh = h * resolution;
        var tex = new Texture2D(texw, texh, TextureFormat.RGBA32, false);
        
        foreach (var x in ..grid.GetLength(0))
            foreach (var y in ..grid.GetLength(1))
            {
                var T = grid[x, y];

                if (!T.HasValue)
                {
                    tex.SetPixels(x * resolution, y * resolution, resolution, resolution, new[]{Color.grey});
                    continue;
                }

                var t = T.Value;

                if (!t.isPlayer && t.faces.AreEqual() && !t.faces.Up.IsPullable && !t.faces.Down.IsPullable)
                {
                    Color[] outlineCol = { Color.black };
                    tex.SetPixels(x * resolution, y * resolution, 1, resolution, outlineCol);
                    tex.SetPixels(x * resolution+1, y * resolution, resolution-1, 1, outlineCol);
                    tex.SetPixels(x * resolution, (y+1) * resolution -1, 1, resolution-1, outlineCol);
                    tex.SetPixels((x+1) * resolution -1, y * resolution +1, resolution-2, 1, outlineCol);

                    var color = t.faces.Up.IsPortalable ? Color.white : Color.black;
                    int s = resolution-2*lineWidth;
                    tex.SetPixels(x*resolution + lineWidth, y*resolution + lineWidth, s, s, new[]{color});

                    mask[x, y] = true;
                }
            }
                
        return tex;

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
                int x = (int) (Mathf.Cos(theta) * rad) * xsign;
                int y = (int) (Mathf.Sin(theta) * rad) * ysign;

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
