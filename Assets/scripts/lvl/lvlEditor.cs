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
        [TextArea(20, 20)] public string sample;
        public static Dictionary<int, Tile>[,] grid;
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
            {
                Main.map = new Map(sample);
            } 
            else if (maps.instance.temp.HasValue) 
            {
                Main.map = new Map(maps.instance.temp.Value.lvl);
            } 
            else 
            {
                Main.map = new Map();
                Main.map.Add(Level.New, new ());
            }

            recursion = new ();

            Camera.main.transform.position = (40, 40, -100).v();

            CurrentArea = Main.map.Root;
            CurrentAreaId = -1;

            Open(Main.map.Next());
        }

        public void Open(Floor floor)
        { 
            Main.portals = new(CurrentArea.portals);
            Main.area = CurrentArea;
            grid = floor.level.objs.clone();
            underGrid = floor.level.under;

            recursion.Add((CurrentArea, new Vector2Int[]{}));

            renderManager.Setup(grid, underGrid, true);
            renderManager.RenderEditor(grid, underGrid);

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
            Main.map.Update(new Floor(new Level(grid, underGrid), Main.map.currentFloor.Value.areas));
            
        public static void UpdateArea() =>
            Main.map.UpdateArea(CurrentAreaId, CurrentArea);

        public void PlaceLevel(Vector2Int pos)
        {
            RemoveTile(pos);

            int areaId = underGrid[pos.x, pos.y].lvlId;

            if (areaId > 0) 
            {
                underGrid[pos.x, pos.y].lvlId = -1;

                UpdateFloor();
            }
            else
            {
                CurrentArea.total ++;

                int id = Main.map.currentFloor.Value.areas.FirstAvailableIndex(0);
                Main.map.currentFloor.Value.areas.Add(id, CurrentArea = Area.New);
                CurrentAreaId = id;
                underGrid[pos.x, pos.y].lvlId = id;
                
                Main.map.Add(Floor.New);

                UpdateFloor();

                recursion.Add((CurrentArea, new[]{pos}));

                Open(Main.map.Next());
            }
        }
        public void PlaceLevel(Vector2Int pos, Area area, Level level)
        {
            RemoveTile(pos);

            int areaId = underGrid[pos.x, pos.y].lvlId;

            if (areaId > 0) 
            {
                underGrid[pos.x, pos.y].lvlId = -1;

                UpdateFloor();
            }
            else
            {
                CurrentArea.total ++;

                int id = Main.map.currentFloor.Value.areas.FirstAvailableIndex(0);
                Main.map.currentFloor.Value.areas.Add(id, CurrentArea = area);
                CurrentAreaId = id;
                underGrid[pos.x, pos.y].lvlId = id;
                
                Main.map.Add(new Floor(level, new ()));

                UpdateFloor();

                recursion.Add((CurrentArea, new[]{pos}));

                Open(Main.map.Next());
            }
        }
        
        public static void PlaceUnderTile(Vector2Int pos, UnderTile u)
        {
            underGrid[pos.x, pos.y] = u;

            UpdateFloor();
        }

        public static void PlaceFace(Vector2Int pos, Vector2Int dir, Face f, bool isPlayer) 
        {
            if (grid[pos.x, pos.y].Count == 0)
                grid[pos.x, pos.y] = new Dictionary<int, Tile>{{0, new Tile(Face.New, isPlayer)}};

            grid[pos.x, pos.y][0].faces[dir] = f;
                
            UpdateFloor();
        }

        public static void PlaceTile(Vector2Int pos, Tile t) 
        {
            grid[pos.x, pos.y] = new Dictionary<int, Tile>{{0, t}};
                
            UpdateFloor();
        }

        public static void RemoveTile(Vector2Int pos)
        {
            grid[pos.x, pos.y].Clear();

            UpdateFloor();
        }

        public static void SetAreaMin(Vector2Int min) 
        {
            CurrentArea.Min = (Mathf.Min(min.x, CurrentArea.Max.x - 1), Mathf.Min(min.y, CurrentArea.Max.y - 1)).v();

            UpdateArea();

            DrawAreas();
        }

        public static void SetAreaMax(Vector2Int max) 
        {
            CurrentArea.Max = (Mathf.Max(max.x, CurrentArea.Min.x + 1), Mathf.Max(max.y, CurrentArea.Min.y + 1)).v();

            UpdateArea();

            DrawAreas();
        }
        #endregion editor
    }
}
