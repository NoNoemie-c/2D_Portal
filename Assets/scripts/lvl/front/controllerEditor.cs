using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using portalBan;
using UnityEngine.SceneManagement;
using System.Linq;
using System;
using TMPro;
using System.Text;
using UnityEngine.EventSystems;

namespace lvl 
{
    public sealed class controllerEditor : MonoBehaviour
    {
        private Leveleditor controls;
        private Leveleditorselect selectControls;
        [SerializeField] private float zoomSpeed;
        
        private Vector2 mousePos;

        private static Face next;
        private static bool nextIsPlayer;
        private static UnderTile nextUnder;
        public static bool placeTile = true;
        public static TileRendererEditor rewardDisplay;

        public static bool willPlaceLevel, Selecting, Selected;

        private static Vector2Int selectA, selectB;

        [SerializeField] private LineRenderer prevAreaLine; 
        [SerializeField] private Transform prevAreaEntryParent;
        [SerializeField] private Transform nextAreaParentTransform, currentAreaParentTransform; 
        private static GameObject AreaLinePrefab, CurrentAreaLinePrefab, AreaEntryPrefab, portalButtonPrefab;

        [SerializeField] private Toggle pushable, pullable, portalable, player, goal, playerGoal, enterable;
        private Dictionary<int, Toggle> portalButtons;
        [SerializeField] private Transform canvas;
        [SerializeField] private TMP_InputField text;
        [SerializeField] private Transform background;
        [SerializeField] private SpriteRenderer selectRect;
        [SerializeField] private TMP_Dropdown insertLvlDropDown;
        [SerializeField] private Transform resizeUp, resizeRight, resizeDown, resizeLeft;

        public static (UnderTile under, TileStack tiles)[,] copy;
        
        private void Awake() 
        {
            levels.Setup();
            maps.Setup();

            controls = new Leveleditor();
            controls.Enable();
            controls.keyboardmouse.Do(x => {
                x.zoom.performed += ctx =>
                    zoomCamera(ctx.ReadValue<float>());
                x.moveCam.started += ctx =>
                    mousePos = Coords.MousePos;
                x.tileOrFace.performed += ctx =>
                    PlaceTile(!placeTile);    
                x.select.started += ctx =>
                    StartSelect(Coords.LevelMousePos);
                x.delete.performed += ctx =>
                    Delete();
            });

            selectControls = new Leveleditorselect();
            selectControls.keyboardmouse.Do(x =>  {
                x.zoom.performed += ctx =>
                    zoomCamera(ctx.ReadValue<float>());
                x.moveCam.started += ctx =>
                    mousePos = Coords.MousePos;
                x.delete.started += ctx =>
                    DeleteSelected();
                x.select.started += ctx =>
                    StartSelect(Coords.LevelMousePos); 
                x.deselect.started += ctx =>
                    Deselect();
                x.place.started += ctx =>
                    PlaceSelect();
                x.move.performed += ctx =>
                    Move();
                x.copy.started += ctx =>
                    Copy();
                x.paste.started += ctx =>
                    Paste();
            });

            AreaLinePrefab = Resources.Load<GameObject>("prefabs/AreaLine");
            CurrentAreaLinePrefab = Resources.Load<GameObject>("prefabs/CurrentAreaLine");
            AreaEntryPrefab = Resources.Load<GameObject>("prefabs/AreaEntry");
            portalButtonPrefab = Resources.Load<GameObject>("prefabs/portalButton");

            lvlEditor.OnDrawAreas += DrawAreas;
            lvlEditor.OnEnter += Setup;

            insertLvlDropDown.options =
                    new TMP_Dropdown.OptionData[]{ new TMP_Dropdown.OptionData("null") }
                .Concat(
                    levels.instance.Levels.Select(x => new TMP_Dropdown.OptionData(x.name))).ToList();

            nextIsEnterable(false);
        }

        private void Update() 
        {
            if (controls.keyboardmouse.enabled)
            {
                if (controls.keyboardmouse.moveCam.ReadValue<float>() > 0)
                    moveCamera();

                if (controls.keyboardmouse.place.ReadValue<float>() > 0)
                    place();

                if (controls.keyboardmouse.delete.ReadValue<float>() > 0)
                    if (lvlEditor.grid.validId(Coords.LevelMousePos) && lvlEditor.grid[Coords.LevelMousePos.x, Coords.LevelMousePos.y].stack.Count > 0)
                        lvlEditor.RemoveTile(Coords.LevelMousePos);
            } 
            else if (selectControls.keyboardmouse.enabled)
            {
                if (selectControls.keyboardmouse.moveCam.ReadValue<float>() > 0) 
                    moveCamera();
            }

            if (Selecting)
            {
                if ((controls.keyboardmouse.enabled && controls.keyboardmouse.select.ReadValue<float>() == 0) || 
                    (selectControls.keyboardmouse.enabled && selectControls.keyboardmouse.select.ReadValue<float>() == 0))
                    EndSelect(Coords.LevelMousePos);
                else
                {
                    Vector2Int m = Vector2Int.Min(selectA, Coords.LevelMousePos), M = Vector2Int.Max(selectA, Coords.LevelMousePos);

                    selectRect.enabled = true;
                    selectRect.transform.Do(x => 
                    {
                        x.position = Coords.LevelToWorld(m + M) / 2 + (1, 1, 0).v();
                        x.localScale = Coords.LevelToWorld(M - m) + (3, 3, 0).v();
                    });
                }
            }
            else if (!Selected)
                selectRect.enabled = false;
        }

        private void Setup(Floor floor)
        {
            text.text = lvlEditor.CurrentArea.name;

            nextIsEnterable(false);

            willPlaceLevel = false;

            next = new Face(false, false, false, true, Portal.New);
            enterable.isOn = false;
            nextUnder = UnderTile.New;

            portalButtons = new Dictionary<int, Toggle>();

            int count = 0;
            foreach (int i in Main.portals.Keys) 
            {
                Toggle t = Instantiate(portalButtonPrefab, (0, 0f).v(), Quaternion.identity, canvas.GetChild(0)).GetComponentInChildren<Toggle>();

                t.graphic.color = Main.portals[i].color;
                t.transform.parent.GetComponentInChildren<TextMeshProUGUI>().text = $"{i} ";
                t.transform.parent.localPosition = (594, 271 - 100 * count, 0).v(); 
                t.onValueChanged.AddListener(b => nextPortalType(b? i : 0));

                foreach (var g in t.GetComponentsInChildren<Graphic>())
                    g.enabled = true;

                portalButtons.Add(i, t);

                count ++;
            }

            SetupBackgroundAndResizeButtons(lvlEditor.grid.GetLength(0), lvlEditor.grid.GetLength(1));

            PortalGraphGraphic.Instance.Draw(Main.portals);

            renderManager.Setup(ref lvlEditor.grid, ref lvlEditor.underGrid, true);
            Render();
        }
        
        public void DrawAreas((Area, Vector2Int[])? Prev, (Area, Vector2Int[])[] current, (Area, Vector2Int[])[] next)
        {
            Vector3[] corners(Area area) =>
                new Vector2Int[]
                {
                    area.Min,
                    (area.Min.x, area.Max.y - 1).v(),
                    area.Max - (1, 1).v(),
                    (area.Max.x - 1, area.Min.y).v()
                }
                .Select( Coords.LevelToWorld ).ToArray();

            if (Prev.HasValue)
            {
                (Area area, Vector2Int[] entries) prev = Prev.Value;

                prevAreaEntryParent.transform.DestroyChildren();
                foreach (Vector2Int v in prev.entries)
                {
                    SpriteRenderer s = Instantiate(AreaEntryPrefab, Coords.LevelToWorld(v), Quaternion.identity, prevAreaEntryParent).GetComponent<SpriteRenderer>();
                    s.color = new Color(s.color.r, s.color.g, s.color.b, .75f);
                }

                prevAreaLine.SetPositions(corners(prev.area));
            }

            currentAreaParentTransform.DestroyChildren();
            foreach ((Area area, Vector2Int[] entries) subArea in current)
            {
                GameObject area = Instantiate(CurrentAreaLinePrefab, (0, 0, 0).v(), Quaternion.identity, currentAreaParentTransform);

                Transform entriesParent = area.transform.GetChild(0);
                entriesParent.DestroyChildren();
                foreach (Vector2Int v in subArea.entries)
                {
                    SpriteRenderer s = Instantiate(AreaEntryPrefab, Coords.LevelToWorld(v), Quaternion.identity, entriesParent).GetComponent<SpriteRenderer>();
                    s.color = new Color(s.color.r, s.color.g, s.color.b, 1);
                }
                
                SpriteButton currentAreaMin = area.transform.GetChild(1).GetComponent<SpriteButton>();
                currentAreaMin.transform.position = Coords.LevelToWorld(subArea.area.Min) - (1, 1, 0).v();
                currentAreaMin.LeftClickEnd.AddListener( SetAreaMin );
                currentAreaMin.LeftClickStart.AddListener( controls.Disable );
                currentAreaMin.LeftClickEnd.AddListener( controls.Enable );

                SpriteButton currentAreaMax = area.transform.GetChild(2).GetComponent<SpriteButton>();
                currentAreaMax.transform.position = Coords.LevelToWorld(subArea.area.Max) + (1, 1, 0).v();
                currentAreaMax.LeftClickEnd.AddListener( SetAreaMax );
                currentAreaMax.LeftClickStart.AddListener( controls.Disable );
                currentAreaMax.LeftClickEnd.AddListener( controls.Enable );

                area.GetComponent<LineRenderer>().SetPositions(corners(subArea.area));
            }

            nextAreaParentTransform.DestroyChildren();
            foreach ((Area area, Vector2Int[] entries) subArea in next)
            {
                GameObject area = Instantiate(AreaLinePrefab, (0, 0, 0).v(), Quaternion.identity, nextAreaParentTransform.transform.parent);

                Transform entriesParent = area.transform.GetChild(0);
                entriesParent.DestroyChildren();
                foreach (Vector2Int v in subArea.entries)
                {
                    SpriteRenderer s = Instantiate(AreaEntryPrefab, Coords.LevelToWorld(v), Quaternion.identity, entriesParent).GetComponent<SpriteRenderer>();
                    s.color = new Color(s.color.r, s.color.g, s.color.b, .5f);
                }

                area.GetComponent<LineRenderer>().SetPositions(corners(subArea.area));
            }
        }

        public static void EditReward()
        {
            

            rewardDisplay.Render(new Dictionary<int, Tile>{{0, lvlEditor.CurrentArea.reward}}, UnderTile.New, (0, 0).v());
        }

        #region buttons
        private void moveCamera() 
        {
            UnityExtensions.MainCamera.transform.position -= Coords.MousePos - mousePos.V3();
        }

        private void zoomCamera(float f) 
        {
            UnityExtensions.MainCamera.orthographicSize += zoomSpeed * f;
        }

        public void resizeLvl(int dir)
        {
            lvlEditor.Resize(Coords.Dirs[dir]);

            renderManager.Setup(ref lvlEditor.grid, ref lvlEditor.underGrid, editor:true);
            renderManager.Render(ref lvlEditor.grid, ref lvlEditor.underGrid, new Movement[0], 1, false);
            SetupBackgroundAndResizeButtons(lvlEditor.grid.GetLength(0), lvlEditor.grid.GetLength(1));
        }

        private void SetupBackgroundAndResizeButtons(int w, int h)
        {
            var len = (0, 1).Both(lvlEditor.grid.GetLength);
            background.localScale = (len.Item1 * 4, len.Item2 * 4, 1).v();
            background.localPosition = (len.Item1 * 2, len.Item2 * 2, -1).v();

            resizeUp   .position = Vector3.Scale(Coords.LevelToWorld((w, h + 1).v()), (.5f, 1, 1f).v());
            resizeRight.position = Vector3.Scale(Coords.LevelToWorld((w + 1, h).v()), (1, .5f, 1f).v());
            resizeDown .position = Vector3.Scale(Coords.LevelToWorld((w, -2).v()), (.5f, 1, 1f).v());
            resizeLeft .position = Vector3.Scale(Coords.LevelToWorld((-2, h).v()), (1, .5f, 1f).v());
        }

        public void Save() 
        {
            level lvl = new level(Main.map.Root.name, Main.map.ToString());

            maps.instance.temp = null;
            
            if (maps.instance.Maps.Exists(S => S.name == lvl.name))
                maps.instance.Maps.RemoveAt(maps.instance.Maps.FindIndex(S => S.name == lvl.name));
            maps.instance.Maps.Add(lvl);
        }

        public void SaveLvl() 
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("{");
            Main.map.ResizeRoot().Compile(sb);
            sb.Append("};{");
            Main.map.currentFloor.Value.level.Resize().Compile(sb);
            sb.Append("}");

            level lvl = new level(Main.map.Root.name, sb.ToString());

            maps.instance.temp = null;
            
            if (levels.instance.Levels.Exists(S => S.name == lvl.name))
                levels.instance.Levels.RemoveAt(levels.instance.Levels.FindIndex(S => S.name == lvl.name));
            levels.instance.Levels.Add(lvl);
        }

        public void Play() 
        {
            maps.instance.temp = new level(Main.map.Root.name, Main.map.ToString());
            
            SceneManager.LoadScene("game");
        }

        public void SetAreaMin() =>
            lvlEditor.SetAreaMin(Coords.WorldToLevel(Coords.MousePos));

        public void SetAreaMax() =>
            lvlEditor.SetAreaMax(Coords.WorldToLevel(Coords.MousePos) + (1, 1).v());

        private void place() 
        {
            Vector2 mousePos = Coords.WorldToLevelFloat(Coords.MousePos);
            Vector2Int pos = Vector2Int.RoundToInt(mousePos);

            if (!lvlEditor.grid.validId(pos))
                return;

            int areaId = lvlEditor.underGrid[pos.x, pos.y].lvlId;

            if (insertLvlDropDown.value != 0)
            {
                if (areaId > 0)
                {
                    lvlEditor.RemoveLevel(pos);
                    Render();
                }
                else
                {
                    var lvl = levels.instance.Levels[insertLvlDropDown.value - 1].asLvl();
                    lvlEditor.This.PlaceLevel(pos, ref lvl.area, lvl.level);

                    insertLvlDropDown.value = 0;
                }

                return;
            }

            if (areaId > 0 && !willPlaceLevel) 
            { 
                lvlEditor.CurrentAreaId = areaId;

                lvlEditor.recursion.Add((lvlEditor.CurrentArea = Main.map.currentFloor.Value.areas[areaId], new[]{pos}));

                Deselect();
            
                lvlEditor.This.Open(Main.map.Next());
            }
            else 
            {
                if (willPlaceLevel)
                {
                    if (areaId > 0)
                        lvlEditor.RemoveLevel(pos);
                    else
                        lvlEditor.This.PlaceLevel(pos);
                }
                else 
                {
                    if (placeTile)
                    {
                        if (next.IsEnterable)
                        {
                            if (lvlEditor.underGrid[pos.x, pos.y] != nextUnder)
                                lvlEditor.PlaceUnderTile(pos, nextUnder);
                        }
                        else
                        {
                            if (lvlEditor.grid[pos.x, pos.y].stack.Count == 0 || !Tile.PropertiesEqual(lvlEditor.grid[pos.x, pos.y].stack[0], new Tile(next)))
                                lvlEditor.PlaceTile(pos, new Tile(next, nextIsPlayer));
                        }
                    }
                    else 
                    {   
                        Vector2Int dir = (mousePos - pos).closestOrthogonal();
                        if (lvlEditor.grid[pos.x, pos.y].stack.Count == 0 || lvlEditor.grid[pos.x, pos.y].stack[0].faces[dir] != next)
                            lvlEditor.PlaceFace(pos, dir, next);
                    }
                }
            }

            Render();
        }

        public void nextIsPushable(bool b) =>
            next = new Face(b, next.IsPullable, next.IsPortalable, next.IsEnterable, next.CurrentPortal);

        public void nextIsPullable(bool b) =>
            next = new Face(next.IsPushable, b, next.IsPortalable, next.IsEnterable, next.CurrentPortal);

        public void nextIsPortalable(bool b) =>
            next = new Face(next.IsPushable, next.IsPullable, b, next.IsEnterable, next.CurrentPortal);

        public void NextIsPlayer(bool b) =>
            nextIsPlayer = b;

        public void nextUnderIsGoal(bool b) =>
            nextUnder = new UnderTile(nextUnder.StartingPortal, b, nextUnder.IsPlayerGoal, -1);

        public void nextUnderIsPlayerGoal(bool b) =>
            nextUnder = new UnderTile(nextUnder.StartingPortal, nextUnder.IsGoal, b, -1);

        public void Name(string name)
        {
            name = name.Replace("{", "").Replace("}", "");

            ref var a = ref lvlEditor.CurrentArea;
            lvlEditor.CurrentArea = new Area(name, a.Min, a.Max, false, a.reward, a.portals);

            lvlEditor.UpdateArea();
        }

        public void nextIsEnterable(bool b) 
        {
            next = new Face(next.IsPushable, next.IsPullable, next.IsPortalable, !b, next.CurrentPortal);

            player.interactable = pushable.interactable = pullable.interactable = portalable.interactable = b;
            goal.interactable = playerGoal.interactable = !b;
            willPlaceLevel = false;

            if (!b)
                player.isOn = pushable.isOn = pullable.isOn = portalable.isOn = false;
            else
                goal.isOn = playerGoal.isOn = willPlaceLevel = false;
        }

        public void nextPortalType(int t) 
        {
            var portal = new Portal(t);
            next = new Face(next.IsPushable, next.IsPullable, next.IsPortalable, next.IsEnterable, portal);
            nextUnder = new UnderTile(portal, nextUnder.IsGoal, nextUnder.IsPlayerGoal, -1);

            foreach (int T in portalButtons.Keys)
                portalButtons[T].isOn = t == T;

            // enable / disable omega + infinity
        }

        public void NewLevel() =>
            willPlaceLevel = !willPlaceLevel;

        public void BackLevel()
        {
            if (lvlEditor.recursion.Count == 0)
                return;

            lvlEditor.CurrentArea = Area.New;
            lvlEditor.CurrentAreaId = 0;

            lvlEditor.recursion.RemoveAt(lvlEditor.recursion.Count - 1);

            Deselect();

            lvlEditor.This.Open(Main.map.Prev());
        }

        public void NextLevel()
        {
            lvlEditor.CurrentAreaId = 0;
            lvlEditor.recursion.Add((lvlEditor.CurrentArea = Area.New, new Vector2Int[]{}));
            Deselect();
            lvlEditor.This.Open(Main.map.Next());
        }
        
        public void nextPortalOmega(int o) =>
            nextUnder = new UnderTile(new Portal(nextUnder.StartingPortal.type, o, nextUnder.StartingPortal.infinityLevel), nextUnder.IsGoal, nextUnder.IsPlayerGoal, -1);

        public void nextPortalInfinity(int i) =>
            nextUnder = new UnderTile(new Portal(nextUnder.StartingPortal.type, nextUnder.StartingPortal.omegaLevel, i), nextUnder.IsGoal, nextUnder.IsPlayerGoal, -1);

        public void PlaceTile(bool b) 
        {
            if (EventSystem.current.currentSelectedGameObject is not null)
                return;

            placeTile = b;

            foreach (TileRendererEditor t in GetComponentsInChildren<TileRendererEditor>())
                t.UpdateButtons(b);
        }

        public void EndSelect(Vector2Int v)
        {
            selectControls.Enable();
            controls.Disable();
            
            Selecting = false;
            Selected = true;

            selectB = v;
            (selectA, selectB) = (Vector2Int.Min(selectA, selectB), Vector2Int.Max(selectA, selectB));
            selectA.Clamp(lvlEditor.CurrentArea.Min, lvlEditor.CurrentArea.Max); 
            selectB.Clamp(lvlEditor.CurrentArea.Min, lvlEditor.CurrentArea.Max);
        }

        public void StartSelect(Vector2Int v)
        {
            selectRect.gameObject.SetActive(true);
            Selecting = true;
            selectA.Clamp(lvlEditor.CurrentArea.Min, lvlEditor.CurrentArea.Max); 
            selectA = v;
        }

        public void Deselect()
        {
            controls.Enable();
            selectControls.Disable();

            selectA = selectB = default (Vector2Int);
            Selected = false;
        }

        public void Move()
        {
            if (!Selected)
                return;

            Vector2Int pos = Coords.LevelMousePos, delta = selectB - selectA, posMax = pos + delta;

            for (int x = pos.x; x <= posMax.x; x ++)
                for (int y = pos.y; y <= posMax.y; y ++)
                {
                    Vector2Int v = (x, y).v(), selectPos = posMax - v + selectA;
                    lvlEditor.PlaceUnderTileNoSaving(v,  lvlEditor.underGrid[selectPos.x, selectPos.y]);
                    foreach (var t in lvlEditor.grid[selectPos.x, selectPos.y].stack.Values)
                        lvlEditor.PlaceTileNoSaving(v, t);
                }
            lvlEditor.UpdateFloor();

            DeleteSelected();

            Render();
        }

        public void DeleteSelected()
        {
            if (!Selected)
                return;

            for (int x = selectA.x; x <= selectB.x; x++)
                for (int y = selectA.y; y <= selectB.y; y++)
                {
                    var v = (x, y).v();
                    lvlEditor.RemoveTileNoSaving(v);
                    lvlEditor.PlaceUnderTileNoSaving(v, UnderTile.New);
                }
            lvlEditor.UpdateFloor();

            Render();
        }

        private static void Render() =>
            renderManager.RenderEditor(ref lvlEditor.grid, ref lvlEditor.underGrid);

        public void Delete()
        {    
            if (EventSystem.current.currentSelectedGameObject is not null)
                return;

            lvlEditor.RemoveTileNoSaving(Coords.LevelMousePos);
            lvlEditor.PlaceUnderTileNoSaving(Coords.LevelMousePos, UnderTile.New);

            lvlEditor.UpdateFloor();

            Render();
        }

        public void PlaceSelect()
        {
            Vector2 mousePos = Coords.WorldToLevelFloat(Coords.MousePos);
            Vector2Int pos = Vector2Int.RoundToInt(mousePos);

            if (!new BoundsInt(selectA.V3(), (selectB-selectA).V3()).Contains(pos.V3()))
                return;

            if (!lvlEditor.grid.validId(pos)) 
                return;

            if (next.IsEnterable)
                for (int x = selectA.x; x <= selectB.x; x ++)
                    for (int y = selectA.y; y <= selectB.y; y ++)
                        lvlEditor.PlaceUnderTileNoSaving((x, y).v(), nextUnder);
            else
                for (int x = selectA.x; x <= selectB.x; x ++)
                    for (int y = selectA.y; y <= selectB.y; y ++)
                        lvlEditor.PlaceTileNoSaving((x, y).v(), new Tile(next, nextIsPlayer));
            lvlEditor.UpdateFloor();
                
            Render();
        }

        public void Copy()
        {
            if (!Selected || EventSystem.current.currentSelectedGameObject is not null)
                return;

            copy = new (UnderTile, TileStack)[selectB.x - selectA.x + 1, selectB.y - selectA.y + 1];

            for (int x = selectA.x; x <= selectB.x; x ++)
                for (int y = selectA.y; y <= selectB.y; y ++)
                    copy[x - selectA.x, y - selectA.y] = (lvlEditor.underGrid[x, y], new (lvlEditor.grid[x, y]));
        }

        public void Paste()
        {
            if (!Selected || copy is null || selectB.x - selectA.x + 1 != copy.GetLength(0) || selectB.y - selectA.y + 1 != copy.GetLength(1) || EventSystem.current.currentSelectedGameObject is not null)
                return;

            foreach (Vector2Int v in copy.GetAllIndices())
            {
                lvlEditor.PlaceUnderTileNoSaving(selectA + v, copy[v.x, v.y].under);
                foreach (var t in copy[v.x, v.y].tiles.stack.Values)
                    lvlEditor.PlaceTileNoSaving(selectA + v, t);
            }
            lvlEditor.UpdateFloor();

            Render();
        }
        #endregion buttons
    }
}