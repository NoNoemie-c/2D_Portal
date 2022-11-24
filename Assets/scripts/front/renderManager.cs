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
    private static TileRendererGame[,] renderers;
    private static UnderTileRenderer[,] underRenderers;
    private static List<Task> renders = new List<Task>();

    public void Awake() 
    {
        TileRendererGamePrefab = Resources.Load<GameObject>("prefabs/TileRenderGamePrefab");
        TileRendererEditorPrefab = Resources.Load<GameObject>("prefabs/TileRenderGameEditorPrefab");
        underTilePrefab = Resources.Load<GameObject>("prefabs/UnderTilePrefab");
        bulletPrefab = Resources.Load<GameObject>("prefabs/bullet");

        transform = GetComponent<Transform>();
    }

    public static void Setup(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid, GameObject tilePrefab) 
    {
        renderers = new TileRendererGame[grid.GetLength(0), grid.GetLength(1)];
        underRenderers = new UnderTileRenderer[grid.GetLength(0), grid.GetLength(1)];
        
        foreach(TileRendererGame m in transform.GetComponentsInChildren<TileRendererGame>())
            Destroy(m.gameObject);

        foreach(UnderTileRenderer m in transform.GetComponentsInChildren<UnderTileRenderer>())
            Destroy(m.gameObject);
        
        renderers = grid.ToIEnumerableId()
            .Select(x => Instantiate(tilePrefab, (x.i.x, x.i.y, 0f).v() * 4 + (2, 2, 0f).v(), Quaternion.identity, transform).GetComponent<TileRendererGame>())
            .ToArray2D(grid.GetLength(0));
        underRenderers = underGrid.ToIEnumerableId()
            .Where(x => x.x != UnderTile.New || tilePrefab == TileRendererEditorPrefab)
            .Select(x => (Instantiate(underTilePrefab, x.i.V3() * 4 + (2, 2, 0f).v(), Quaternion.identity, transform).GetComponent<UnderTileRenderer>(), x.i))
            .Foreach(x => x.Item1.Render(underGrid[x.i.x, x.i.y], grid[x.i.x, x.i.y].Values.ToList(), x.i))
            .ToArray2D(grid.GetLength(0), x => x.Item1);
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
        foreach (TileRendererGame t in renderers)
            t.cancel = true;

        renderers.ToIEnumerableId().Foreach(x => 
        {
            if (!optimised || Main.moves.Exists(m => m.start.pos.V2() == x.i || m.end.next.pos.V2() == x.i))
                x.x.Render(grid[x.i.x, x.i.y], underGrid[x.i.x, x.i.y], x.i);
        })// only call render when it changed
            .Foreach(x => { // maybe use anims'order for sprites layering
                Movement m;
                if ((m = Main.moves.Find(m => m.end.next.pos.V2() == x.i)) != default(Movement))
                    x.x.Anim(m, 40, inflation, grid[x.i.x, x.i.y].Values.Any(t => t.isPlayer)? "player anim" : "anim");
            });

        Main.moves.Clear();
    }

    public static void RenderUnder(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid, float inflation = 1) =>
        underGrid.ToIEnumerableId().Foreach(x => underRenderers[x.i.x, x.i.y]?.Render(x.x, grid[x.i.x, x.i.y].Values.ToList(), x.i));

    public static async void RenderReset(Dictionary<int, Tile>[,] grid, Dictionary<int, Tile>[,] prevGrid, UnderTile[,] underGrid) 
    {
        foreach (TileRendererGame t in renderers)
            t.cancel = true;

        renders = new List<Task>();

        prevGrid.ToIEnumerableId().Foreach(x => 
        { 
            if (x.x.Values.Any(t => t.isPlayer || t.faces.Values.Any(f => f.IsPushable) || t.faces.Values.Any(f => f.IsPullable)))
                renders.Add(renderers[x.i.x, x.i.y].Fade(200));
        });

        await Task.WhenAll(renders.ToArray());

        Render(grid, underGrid, 1, false);
    }

    public static void RenderEditor(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid) =>
        grid.ToIEnumerableId().Foreach(x => renderers[x.i.x, x.i.y].Render(x.x, underGrid[x.i.x, x.i.y], x.i))
            .Foreach(x => underRenderers[x.i.x, x.i.y].Render(underGrid[x.i.x, x.i.y], grid[x.i.x, x.i.y].Values.ToList(), x.i));
}