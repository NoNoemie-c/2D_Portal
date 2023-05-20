using UnityEngine;
using System.Collections.Generic;
using portalBan;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Diagnostics;

public sealed class renderManager : MonoBehaviour 
{
    public static GameObject TileRendererGamePrefab, TileRendererEditorPrefab, underTilePrefab, bulletPrefab;
    public static new Transform transform;
    private static TileRenderer[,] renderers;
    private static UnderTileRenderer[,] underRenderers;
    
    public void Awake() 
    {
        TileRendererGamePrefab = Resources.Load<GameObject>("prefabs/TileRendererGamePrefab");
        TileRendererEditorPrefab = Resources.Load<GameObject>("prefabs/TileRendererEditorPrefab");
        underTilePrefab = Resources.Load<GameObject>("prefabs/UnderTilePrefab");
        bulletPrefab = Resources.Load<GameObject>("prefabs/bullet");

        transform = GetComponent<Transform>();

        PlayerEyeAnim._coroutiner = this;
    }

    public static void Setup(ref TileStack[,] grid, ref UnderTile[,] underGrid, bool editor) 
    {
        transform.DestroyChildren();
        
        renderers = new TileRenderer[grid.GetLength(0), grid.GetLength(1)];
        underRenderers = new UnderTileRenderer[grid.GetLength(0), grid.GetLength(1)];
        foreach (int x in ..grid.GetLength(0))
            foreach (int y in ..grid.GetLength(1))
            {
                renderers[x, y] = Instantiate(
                        editor? TileRendererEditorPrefab : TileRendererGamePrefab, 
                        Coords.LevelToWorld((x, y).v()), Quaternion.identity, transform)
                    .GetComponent<TileRenderer>();
                if (editor || !underGrid[x, y].IsEmpty())
                    underRenderers[x, y] = Instantiate(underTilePrefab, Coords.LevelToWorld((x, y).v()), Quaternion.identity, transform).GetComponent<UnderTileRenderer>();
            }

        RenderUnder(ref grid, ref underGrid);
    }
    
    public static Action Shoot(Vector2Int pos, Vector2Int dir, Vector2Int end, Color c, Action a) 
    {
        bullet b = Instantiate(bulletPrefab, pos.V3(), Quaternion.AngleAxis(Vector2.Angle(Vector2.up, dir), (0, 0, 1).v())).GetComponent<bullet>();

        b.color = c;
        b.dir = dir;
        b.end = end;
        b.death = a;
        
        return b.die;
    }

    public static void Render(ref TileStack[,] grid, ref UnderTile[,] underGrid, IEnumerable<Movement> moves, float inflation = 1, bool optimised = true) 
    {
        foreach (TileRenderer t in renderers)
            t.cancel = true;

        //var sw = new Stopwatch();
        //sw.Start();

        moves = moves.DefaultIfEmpty(Movement.zero);

        // hashset ?
        foreach (int x in ..renderers.GetLength(0))
            foreach (int y in ..renderers.GetLength(1))
            {
                var r = renderers[x, y];
                var v = (x, y).v();
    
                if (!optimised || moves.Any(m => m.start.pos.V2() == v || m.start.next.pos.V2() == v || m.end.pos.V2() == v|| m.end.next.pos.V2() == v))
                    r.Render(grid[x, y], underGrid[x, y], v);
           
                Movement m = moves.FirstOrDefault(m => m.end.next.pos.V2() == v);
                if (m != default(Movement))
                    r.Anim(m, 40, inflation, grid[x, y].stack.Values.Any(t => t.isPlayer)? "player anim" : "anim");
            };
        
    
        //sw.Stop();
        //print(sw.ElapsedMilliseconds);
    }

    public static void RenderUnder(ref TileStack[,] grid, ref UnderTile[,] underGrid) 
    {
        foreach (int x in ..underRenderers.GetLength(0))
            foreach (int y in ..underRenderers.GetLength(1))
            {
                var v = grid[x, y].stack.Values.ToArray();
                underRenderers[x, y]?.Render(underGrid[x, y], ref v, (x, y).v());
            }
    }

    public static async void RenderReset(TileStack[,] grid, UnderTile[,] underGrid)
    {
        foreach (TileRendererGame t in renderers)
            t.cancel = true;

        _fadeAll(ref grid);

        await 200.Milliseconds();
        
        Render(ref grid, ref underGrid, Enumerable.Empty<Movement>(), 1, false);
    }

    private static void _fadeAll(ref TileStack[,] grid)
    {
        foreach (int x in ..renderers.GetLength(0))
            foreach (int y in ..renderers.GetLength(1))
                if (grid[x, y].stack.Values.Any(t => t.isPlayer || t.faces.Any(f => f.IsPushable) || t.faces.Any(f => f.IsPullable)))
                    renderers[x, y].Fade(200);
    }

    public static void RenderEditor(ref TileStack[,] grid, ref UnderTile[,] underGrid)
    {
        foreach (int x in ..renderers.GetLength(0))
            foreach (int y in ..renderers.GetLength(1))
            {
                var v = (x, y).v();
                var u = underGrid[x, y];
                var t = grid[x, y];

                renderers[x, y].Render(t, u, v);
                var tiles = t.stack.Values.ToArray();
                underRenderers[x, y].Render(u, ref tiles, v);
            }
    }
}