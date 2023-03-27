using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using portalBan;
using System.Text;
using System;
using System.Linq;

namespace lvl
{
    public sealed class lvlEditor : MonoBehaviour
    {
        [TextArea(0, 20)] public string sample;
        public static TileStack[,] grid;
        public static UnderTile[,] underGrid;

        public static lvlEditor This;

        public static Area CurrentArea;
        public static int CurrentAreaId;

        public static Action<(Area, Vector2Int[])?, (Area, Vector2Int[])[], (Area, Vector2Int[])[]> OnDrawAreas;
        public static Action<Floor> OnEnter;

        public static List<(Area, Vector2Int[])> recursion;

        private void Awake() 
        {
            This = this;

            if (!string.IsNullOrEmpty(sample)) 
                Main.map = new Map(sample);
            else if (maps.instance.temp.HasValue) 
                Main.map = new Map(maps.instance.temp.Value.lvl);
            else 
            {
                Main.map = new Map();
                Main.map.Add(Level.New, new ());
            }

            recursion = new();

            CurrentArea = Main.map.Root;
            CurrentAreaId = -1;
            Main.DontShow = new();
            
            UnityExtensions.MainCamera.transform.position = Coords.LevelToWorld((CurrentArea.Max - CurrentArea.Min) / 2) + (0, 0, -10).v();
            UnityExtensions.MainCamera.orthographicSize =  Mathf.Max(CurrentArea.Max.x - CurrentArea.Min.x, UnityExtensions.MainCamera.aspect * (CurrentArea.Max.y - CurrentArea.Min.y)) + 2;

            Open(Main.map.Next());
        }

        public void Open(in Floor floor)
        { 
            Main.portals = new(CurrentArea.portals);
            Main.area = CurrentArea;
            grid = floor.level.objs.clone();
            underGrid = floor.level.under;

            recursion.Add((CurrentArea, new Vector2Int[]{}));

            DrawAreas();

            OnEnter.Invoke(floor); 
        }

        private static void DrawAreas() 
        {
            OnDrawAreas.Invoke(
                recursion.Count == 0? 
                    null : 
                    recursion[0],
                Main.map.underFloor is null?
                    new []{(CurrentArea, new Vector2Int[]{})} :
                    Main.map.underFloor.Value.areas.Select(area => (area.Value, 
                        Main.map.underFloor.Value.level.under.ToIEnumerableId().Where(x => x.x.lvlId == area.Key).Select(x => x.i).ToArray()
                    )).ToArray(),
                Main.map.currentFloor.Value.areas.Select(area => (area.Value, 
                    underGrid.ToIEnumerableId().Where(x => x.x.lvlId == area.Key).Select(x => x.i).ToArray()
                )).ToArray()
            );
        }

        #region editor
        public static void UpdateFloor() =>
            Main.map.Update(new Floor(new Level(ref grid, ref underGrid), Main.map.currentFloor.Value.areas));
            
        public static void UpdateArea() =>
            Main.map.UpdateArea(CurrentAreaId, CurrentArea);

        private static void AddArea(in Vector2Int pos, in Area area)
        {
            int id = Main.map.currentFloor.Value.areas.FirstAvailableIndex(0);
            Main.map.currentFloor.Value.areas.Add(id, CurrentArea = area);
            CurrentAreaId = id;
            underGrid[pos.x, pos.y] = new UnderTile(Portal.New, false, false, id);
        }

        private void Next(in Vector2Int pos)
        {
            UpdateFloor();

            recursion.Add((CurrentArea, new[] { pos }));

            Open(Main.map.Next());
        }

        public void PlaceLevel(in Vector2Int pos)
        {
            RemoveTile(pos);

            AddArea(pos, Area.New);

            if (Main.map.currentId == Main.map.FloorCount - 1)
                Main.map.Add(Floor.New);

            Next(pos);
        }
        public void PlaceLevel(in Vector2Int pos, ref Area area, in Level level)
        {
            RemoveTile(pos);

            area = new Area(area.name, pos, pos + (level.objs.GetLength(0) - 1, level.objs.GetLength(1) - 1).v(), false, area.reward, area.portals);

            AddArea(pos, area);
            
            if (Main.map.currentId == Main.map.FloorCount - 1)
                Main.map.Add(Floor.New);

            Next(pos);

            var objs = level.GetObjs(area);
            var under = level.GetUnder(area);

            foreach (Vector2Int v in objs.GetAllIndices())
            {
                PlaceUnderTileNoSaving(pos + v, under[v.x, v.y]);
                foreach (var t in objs[v.x, v.y].stack.Values)
                    PlaceTileNoSaving(pos + v, t);
            }
            UpdateFloor();

            CurrentArea = area;
            CurrentAreaId = Main.map.currentFloor.Value.areas.FirstAvailableIndex(0);
            
            OnEnter.Invoke(new Floor(level, new()));

            DrawAreas();
        }

        public static void PlaceUnderTile(in Vector2Int pos, in UnderTile u)
        {
            underGrid[pos.x, pos.y] = u;

            UpdateFloor();
        }

        public static void PlaceFace(in Vector2Int pos, in Vector2Int dir, in Face f) 
        {
            if (grid[pos.x, pos.y].stack.Count == 0)
                grid[pos.x, pos.y] = new TileStack(new Dictionary<int, Tile>{{0, new Tile(new Face(false, false, false, true, Portal.New))}});

            var t = grid[pos.x, pos.y].stack[0];
            grid[pos.x, pos.y].stack[0] = new Tile(t.isPlayer, 
                dir switch
                {
                    (0 , 1) => new TileFaces(f         , t.faces.Right, t.faces.Down, t.faces.Left),
                    (1 , 0) => new TileFaces(t.faces.Up, f            , t.faces.Down, t.faces.Left),
                    (0 ,-1) => new TileFaces(t.faces.Up, t.faces.Right, f           , t.faces.Left),
                    (-1, 0) => new TileFaces(t.faces.Up, t.faces.Right, t.faces.Down, f           ),
                    _ => throw new IndexOutOfRangeException(nameof(dir))
                });
                
            UpdateFloor();
        }

        public static void PlaceTile(in Vector2Int pos, in Tile t) 
        {
            grid[pos.x, pos.y] = new TileStack(new Dictionary<int, Tile>{{0, t}});
                
            UpdateFloor();
        }

        public static void RemoveTile(in Vector2Int pos)
        {
            grid[pos.x, pos.y].stack.Clear();

            UpdateFloor();
        }

        #region NoSaving
        public static void PlaceUnderTileNoSaving(in Vector2Int pos, in UnderTile u) =>
            underGrid[pos.x, pos.y] = u;
        public static void PlaceFaceNoSaving(in Vector2Int pos, in Vector2Int dir, in Face f) 
        {
            if (grid[pos.x, pos.y].stack.Count == 0)
                grid[pos.x, pos.y] = new TileStack(new Dictionary<int, Tile>{{0, new Tile(new Face(false, false, false, true, Portal.New))}});

            var t = grid[pos.x, pos.y].stack[0];
            grid[pos.x, pos.y].stack[0] = new Tile(t.isPlayer, 
                dir switch
                {
                    (0 , 1) => new TileFaces(f         , t.faces.Right, t.faces.Down, t.faces.Left),
                    (1 , 0) => new TileFaces(t.faces.Up, f            , t.faces.Down, t.faces.Left),
                    (0 ,-1) => new TileFaces(t.faces.Up, t.faces.Right, f           , t.faces.Left),
                    (-1, 0) => new TileFaces(t.faces.Up, t.faces.Right, t.faces.Down, f           ),
                    _ => throw new IndexOutOfRangeException(nameof(dir))
                });
        }
        public static void PlaceTileNoSaving(in Vector2Int pos, in Tile t) =>
            grid[pos.x, pos.y] = new TileStack(new Dictionary<int, Tile>{{0, t}});
        public static void RemoveTileNoSaving(in Vector2Int pos) =>
            grid[pos.x, pos.y].stack.Clear();
        #endregion NoSaving

        public static void SetAreaMin(in Vector2Int min) 
        {
            ref var a = ref CurrentArea;
            CurrentArea = new Area(a.name, (Mathf.Min(min.x, a.Max.x - 1), Mathf.Min(min.y, a.Max.y - 1)).v(), a.Max, false, a.reward, a.portals);

            UpdateArea();

            DrawAreas();
        }
        public static void SetAreaMax(in Vector2Int max) 
        {
            ref var a = ref CurrentArea;
            CurrentArea = new Area(a.name, a.Min, (Mathf.Max(max.x, a.Min.x + 1), Mathf.Max(max.y, a.Min.y + 1)).v(), false, a.reward, a.portals);

            UpdateArea();

            DrawAreas();
        }

        public static void RemoveLevel(in Vector2Int pos)
        {
            underGrid[pos.x, pos.y] = new UnderTile(Portal.New, false, false, -1);

            UpdateFloor();
        }

        public static void Resize(in Vector2Int delta)
        {
            var len = (0, 1).v().Both( grid.GetLength );
            var newLen = len + delta.Abs();
            var negDelta = (delta.x < 0 ? delta.x : 0, delta.y < 0 ? delta.y : 0).v();

            var newGrid = new TileStack[newLen.x, newLen.y];
            var newUnderGrid = new UnderTile[newLen.x, newLen.y];

            foreach (int x in ..newLen.x)
                foreach (int y in ..newLen.y)
                {
                    print("x: " + x + " y: " + y + " oldX: " + (x + negDelta.x) + " oldY: " + (y + negDelta.y));
                    newGrid[x, y] = x < -negDelta.x || x > len.x-1 - negDelta.x || y < -negDelta.y || y > len.y-1 - negDelta.y ? 
                        new TileStack(new Dictionary<int, Tile>()) : 
                        grid[x + negDelta.x, y + negDelta.y];
                    newUnderGrid[x, y] = x < -negDelta.x || x > len.x-1 - negDelta.x || y < -negDelta.y || y > len.y-1 - negDelta.y ? 
                        UnderTile.New : 
                        underGrid[x + negDelta.x, y + negDelta.y];
                }
        
            // add - negDelta to all areas corners
            Dictionary<int, Area> updates = new();
            foreach (var pair in Main.map.currentFloor.Value.areas)
                updates.Add(pair.Key, new Area(pair.Value.name, pair.Value.Min - negDelta, pair.Value.Max - negDelta, pair.Value.completed, pair.Value.reward, pair.Value.portals));
            foreach (var pair in updates)
                Main.map.UpdateArea(pair.Key, pair.Value);

            grid = newGrid;
            underGrid = newUnderGrid;

            UpdateFloor();
        }
        #endregion editor
    }
}
