using UnityEngine;
using portalBan;
using System.Collections.Generic;
using System;
using System.Linq;
using UnityEditor.Experimental.GraphView;

// todo: wallportals, groundportals, goal, playergoal, player // also portalability
// ez way : abstract, interesting way, symbols, hopefully thematic

//drawing a mesh directly is more efficient (not sure if by a lot tho)
public static class NextLvlTextureGenerator
{
    private const int 
        SIN_PRECISION = 6, 
        FACE_RADIUS = 100, 
        PLAYER_EYE_SIZE = 30, 
        MOVE_TRI_DIST = 50, 
        MOVE_TRI_SIZE = 10; 
    private static readonly Color 
        PORTALABLE_COLOR = Color.white, 
        NONPORTALABLE_COLOR = Color.black, 
        PULL_COLOR = Color.magenta, 
        PUSH_COLOR = Color.cyan, 
        PLAYER_EYE_COLOR = Color.black;

    public static Texture2D Make(ref Tile?[,] grid, ref UnderTile[,] under, int resolution, int width, int rad, int dotlen)
    {
        var borders = new List<List<(Vector2Int, Color, bool)>>();
        int w = grid.GetLength(0), h = grid.GetLength(1);

        int texw = w * resolution, texh = h * resolution;
        var tex = new Texture2D(texw, texh, TextureFormat.RGBA32, false);
        
        foreach (var x in ..w)
            foreach (var y in ..h)
            {
                var T = grid[x, y];

                drawUnderTile(under[x, y], (x, y).v());

                if (!T.HasValue) 
                    continue; // leave pixels transparent

                var t = T.Value;

                drawTile(t, (x, y).v());
                if (t.faces.Any(f => f.IsPullable || f.IsPushable))
                    drawBorder((x, y).v().ToSquare(FACE_RADIUS).ToList(), new List<Color> {Color.black, Color.black, Color.black, Color.black}, Enumerable.Range(0, 4).Select(x => t.faces[x].IsEnterable).ToList());
                else
                    foreach (var d in Coords.Dirs)
                    {
                        var p1x = x + d.x;
                        var p1y = y + d.y;
                        var p2x = -p1y;
                        var p2y = p1x;
                        
                        if (grid[p1x, p1y] is not null && grid[p2x, p2y] is not null)
                            ;//borders[].Add(((p1x + p2x, p1y, p2y).v() * FACE_RADIUS, Color.black, t.faces[d.x].IsEnterable));
                    }
                // add to the borders : find a border with 2 common corners, then insert the 2 other pts in between, or add a new border to the list
            }
                
        return tex;

        void drawUnderTile(in UnderTile u, Vector2Int pos)
        {
            
        }

        void drawTile(in Tile t, Vector2Int pos)
        {
            if (t.isPlayer)
                drawSquare(pos, PLAYER_EYE_SIZE, PLAYER_EYE_COLOR);

            // if adj borders are full, corner
            /*foreach ((Vector2Int dir, Face f) in t.faces.EnumerateCoords) 
            {
                if (f.IsEnterable)
                    continue;     

                //drawTriangle(pos + dir * FACE_RADIUS, -dir, FACE_RADIUS, f.IsPortalable? PORTALABLE_COLOR : NONPORTALABLE_COLOR); 
                if (f.IsPullable)
                    drawTriangle(pos + dir * MOVE_TRI_DIST, dir, MOVE_TRI_SIZE, PULL_COLOR);  
                if (f.IsPushable)
                    drawTriangle(pos + dir * MOVE_TRI_DIST, -dir, MOVE_TRI_SIZE, PUSH_COLOR); 
                // portals
            }*/
        }
 
        void drawBorder(List<Vector2Int> nodes, List<Color> colors, List<bool> isEnterable) // inside or outside
        {
            drawNode(0, 1, ^1);
            for (int i = 1; i < nodes.Count-1; i++)
            {
                drawNode(i, i+1, i-1);
            }
            drawNode(^1, 0, ^2);

            void drawNode(Index first, Index second, Index prev)
            {
                if (isEnterable[first])
                    drawDottedLine(nodes[first], nodes[second], colors[first]);
                else
                    drawLine(nodes[first], nodes[second], colors[first]);
                drawCorner(nodes[first], getQuadrant(nodes[first], nodes[prev], nodes[second]));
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

            void drawLine(Vector2Int a, Vector2Int b, Color col) // parameter : direction
            {
                if (a.x == b.x)
                    tex.SetPixels(a.x, rad + a.y, width, b.y - a.y -2*rad, new []{col}); // neg are not supported
                else
                    tex.SetPixels(rad + a.x, a.y, b.x - a.x -2*rad, width, new []{col});
            }        

            void drawDottedLine(Vector2Int a, Vector2Int b, Color col) // parameter : direction
            {
                if (a.x == b.x)
                {
                    int pos = rad;
                    while (pos < (b.y - a.y).Abs() -rad)
                    {
                        tex.SetPixels(a.x, pos+ a.y, width, dotlen, new []{col});
                        pos += 2*dotlen;
                    }
                }
                else
                {
                    int pos = rad;
                    while (pos < (b.x - a.x).Abs() -rad)
                    {
                        tex.SetPixels(pos+ a.x, a.y, dotlen, width, new []{col});
                        pos += 2*dotlen;
                    }
                }
            }

            void drawCorner(Vector2Int pos, int quadrant)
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

                var conversion = 2 / (rad*Mathf.PI);
                foreach (var t in ..rad)
                {
                    var theta = t*conversion;
                    int x = (int) fastCos(theta) * rad * xsign;
                    int y = (int) fastSin(theta) * rad * ysign;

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

            /* void drawDottedCorner(Vector2Int pos, int quadrant)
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

                var conversion = 2 / (rad*Mathf.PI);
                for (int t = 0; t < rad; t += dotlen)
                {
                    var alpha = t*conversion;
                    for (int j = 0; j < dotlen; j++)
                    {
                        var theta = alpha + j*conversion;
                        int x = (int) fastCos(theta) * rad * xsign;
                        int y = (int) fastSin(theta) * rad * ysign;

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
            } */
        }  

        void drawTriangle(Vector2Int pos, Vector2Int dir, int height, Color col)
        {
            var h = pos;
            var norm = (dir.y, dir.x).v();
            for (int i = 0; i < height; i++)
            {
                var v = h;
                var nv = h;
                for (int j = i; j < height; j ++)
                {
                    tex.SetPixel(v.x, v.y, col);
                    tex.SetPixel(nv.x, nv.y, col);

                    v += norm;
                    nv -= norm;
                }

                h += dir;
            }
        }

        void drawCircle(Vector2Int pos, int r, Color col)
        {
            var perimeter = r*2*Mathf.PI;
            for (int i = 0; i < perimeter; i ++)
            {
                var theta = i/perimeter;
                int x = (int) fastCos(theta);  
                int y = (int) fastSin(theta);

                for (int j = 0; i < r; i ++)
                {
                    var ratio = j/(float) r;
                    tex.SetPixel( 
                        pos.x + (int) (x * ratio),
                        pos.y + (int) (y * ratio), 
                        col);
                }
            }
        }
 
        void drawSquare(Vector2Int pos, int radius, Color col)
        {
            tex.SetPixels(pos.x - radius, pos.y - radius, radius, radius, new []{col});
        } 
           
        float fastCos(float x)
        {
            var sum = 1f;
            var currentPow = 1f;
            var currentFac = 1;

            for (int k = 2; k < SIN_PRECISION*2; k+=2)
            {
                currentPow *= x*x;
                currentFac *= k*(k-1);
                sum += currentPow / currentFac * (k % 4 == 0? 1 : -1);
            }

            return sum;
        }
        float fastSin(float x)
        {
            var sum = x;
            var currentPow = x;
            var currentFac = 1;
            
            for (int k = 3; k < SIN_PRECISION*2+1; k+=2)
            {
                currentPow *= x;
                currentFac *= k*(k+1);
                sum += currentPow / currentFac * (k-1 % 4 == 0? 1 : -1);
            }

            return sum;
        }
    }
} 