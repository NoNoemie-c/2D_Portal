using UnityEngine;
using System.Collections.Generic;
using portalBan;
using System;
using System.Threading.Tasks;
using System.Linq;

public sealed class renderManager : MonoBehaviour 
{
    public static GameObject TileRendererGamePrefab, TileRendererEditorPrefab, underTilePrefab, bulletPrefab;
    public static new Transform transform;
    private static TileRenderer[,] renderers;
    private static UnderTileRenderer[,] underRenderers;
    private static List<Task> renders = new List<Task>();

    public void Awake() 
    {
        TileRendererGamePrefab = Resources.Load<GameObject>("prefabs/TileRendererGamePrefab");
        TileRendererEditorPrefab = Resources.Load<GameObject>("prefabs/TileRendererEditorPrefab");
        underTilePrefab = Resources.Load<GameObject>("prefabs/UnderTilePrefab");
        bulletPrefab = Resources.Load<GameObject>("prefabs/bullet");

        transform = GetComponent<Transform>();
    }

    public static void Setup(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid, bool editor) 
    {
        transform.DestroyChildren();
        
        renderers = new TileRenderer[grid.GetLength(0), grid.GetLength(1)];
        foreach (int x in ..grid.GetLength(0))
            foreach (int y in ..grid.GetLength(1))
                renderers[x, y] = Instantiate(
                    editor? TileRendererEditorPrefab : TileRendererGamePrefab, 
                    Coords.LevelToWorld((x, y).v()), Quaternion.identity, transform)
                .GetComponent<TileRenderer>();

        underRenderers = new UnderTileRenderer[grid.GetLength(0), grid.GetLength(1)];
        foreach (int x in ..grid.GetLength(0))
            foreach (int y in ..grid.GetLength(1))
                if (editor || underGrid[x, y].IsEmpty())
                    underRenderers[x, y] = Instantiate(underTilePrefab, Coords.LevelToWorld((x, y).v()), Quaternion.identity, transform).GetComponent<UnderTileRenderer>();

        RenderUnder(grid, underGrid);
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

    public static void Render(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid, float inflation = 1, bool optimised = true) 
    {
        foreach (TileRenderer t in renderers)
            t.cancel = true;

        foreach (int x in ..renderers.GetLength(0))
            foreach (int y in ..renderers.GetLength(1))
            {
                var r = renderers[x, y];
                var v = (x, y).v();
    
                if (!optimised || Main.moves.Exists(m => m.start.pos.V2() == v || m.end.next.pos.V2() == v))
                    r.Render(grid[x, y], underGrid[x, y], v);
           
                Movement m = Main.moves.Find(m => m.end.next.pos.V2() == v);
                if (m != default(Movement))
                    ((TileRendererGame) r).Anim(m, 40, inflation, grid[x, y].Values.Any(t => t.isPlayer)? "player anim" : "anim");
            };

        Main.moves.Clear();
    }

    public static void RenderUnder(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid) 
    {
        foreach (int x in ..underRenderers.GetLength(0))
            foreach (int y in ..underRenderers.GetLength(1))
                underRenderers[x, y]?.Render(underGrid[x, y], grid[x, y].Values.ToArray(), (x, y).v());
    }

    public static async void RenderReset(Dictionary<int, Tile>[,] grid, Dictionary<int, Tile>[,] prevGrid, UnderTile[,] underGrid)
    {
        foreach (TileRendererGame t in renderers)
            t.cancel = true;

        renders = new List<Task>();

        fadeAll(grid);

        await Task.WhenAll(renders.ToArray());

        Render(grid, underGrid, 1, false);

        static void fadeAll(Dictionary<int, Tile>[,] grid)
        {
            foreach (int x in ..renderers.GetLength(0))
                foreach (int y in ..renderers.GetLength(1))
                    if (grid[x, y].Values.Any(t => t.isPlayer || t.faces.Values.Any(f => f.IsPushable) || t.faces.Values.Any(f => f.IsPullable)))
                        renders.Add(((TileRendererGame)renderers[x, y]).Fade(200));
        }
    }

    public static void RenderEditor(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid)
    {
        foreach (int x in ..renderers.GetLength(0))
            foreach (int y in ..renderers.GetLength(1))
            {
                var v = (x, y).v();
                var u = underGrid[x, y];
                var t = grid[x, y];

                renderers[x, y].Render(t, u, v);
                underRenderers[x, y].Render(u, t.Values.ToArray(), v);
            }
    }
}