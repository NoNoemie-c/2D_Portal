using UnityEngine;
using System.Collections.Generic;
using portalBan;
using System;
using System.Threading.Tasks;
using System.Linq;

public sealed class renderManager : MonoBehaviour 
{
    public static GameObject TileRendererPrefab, TileRendererEditorPrefab, underTilePrefab, bulletPrefab;
    public static new Transform transform;
    private static TileRenderer[,] renderers;
    private static UnderTileRenderer[,] underRenderers;
    private static List<Task> renders = new List<Task>();

    public void Awake() 
    {
        TileRendererPrefab = Resources.Load<GameObject>("prefabs/TileRendererPrefab");
        TileRendererEditorPrefab = Resources.Load<GameObject>("prefabs/TileRendererEditorPrefab");
        underTilePrefab = Resources.Load<GameObject>("prefabs/UnderTilePrefab");
        bulletPrefab = Resources.Load<GameObject>("prefabs/bullet");

        transform = GetComponent<Transform>();
    }

    public static void Setup(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid, GameObject tilePrefab) 
    {
        renderers = new TileRenderer[grid.GetLength(0), grid.GetLength(1)];
        underRenderers = new UnderTileRenderer[grid.GetLength(0), grid.GetLength(1)];
        
        foreach(TileRenderer m in transform.GetComponentsInChildren<TileRenderer>())
            Destroy(m.gameObject);

        foreach(UnderTileRenderer m in transform.GetComponentsInChildren<UnderTileRenderer>())
            Destroy(m.gameObject);
        
        renderers = grid.Select((a, x, y) => Instantiate(tilePrefab, (x, y, 0f).v() * 4 + (2, 2, 0f).v(), Quaternion.identity, transform).GetComponent<TileRenderer>());
        underRenderers = underGrid.Select((a, x, y) => 
                (a.ToString() != "00(0)" || tilePrefab == TileRendererEditorPrefab)? 
                    Instantiate(underTilePrefab, (x, y, 0f).v() * 4 + (2, 2, 0f).v(), Quaternion.identity, transform).GetComponent<UnderTileRenderer>() : 
                    null
            ).Foreach((a, x, y) => a?.Render(underGrid[x, y], grid[x, y].Values.ToList(), (x, y).v()));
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

        renderers.Foreach((a, x, y) => 
        {
            if (!optimised || Main.moves.Exists(m => m.start.pos.V2() == (x, y).v() || m.end.next.pos.V2() == (x, y).v()))
                a.Render(grid[x, y], underGrid[x, y], (x, y).v());
        })// only call render when it changed
            .Foreach((a, x, y) => { // maybe use anims'order for sprites layering
                Movement m;
                if ((m = Main.moves.Find(m => m.end.next.pos.V2() == (x, y).v())) != default(Movement))
                    a.Anim(m, 40, inflation, grid[x, y].Values.Any(t => t.isPlayer)? "player anim" : "anim");
            });

        Main.moves.Clear();
    }

    public static void RenderUnder(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid, float inflation = 1) =>
        underGrid.Foreach((a, x, y) => underRenderers[x, y]?.Render(a, grid[x, y].Values.ToList(), (x, y).v()));

    public static async void RenderReset(Dictionary<int, Tile>[,] grid, Dictionary<int, Tile>[,] prevGrid, UnderTile[,] underGrid) 
    {
        foreach (TileRenderer t in renderers)
            t.cancel = true;

        renders = new List<Task>();

        prevGrid.Foreach((a, x, y) => 
        { 
            if (a.Values.Any(t => t.isPlayer || t.faces.Values.Any(f => f.IsPushable) || t.faces.Values.Any(f => f.IsPullable)))
                renders.Add(renderers[x, y].Fade(200));
        });

        await Task.WhenAll(renders.ToArray());

        Render(grid, underGrid, 1, false);
    }

    public static void RenderEditor(Dictionary<int, Tile>[,] grid, UnderTile[,] underGrid) =>
        grid.Foreach((a, x, y) => renderers[x, y].Render(a, underGrid[x, y], (x, y).v()))
            .Foreach((a, x, y) => underRenderers[x, y].Render(underGrid[x, y], grid[x, y].Values.ToList(), (x, y).v()));
}