using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using System;
using TMPro;
using UnityEngine.UI;
using sfx;
using UnityEngine.SceneManagement;
using System.Linq;

namespace portalBan
{
    public sealed class gameSetuper : MonoBehaviour
    {
        [TextArea(0, 100)] public string sample;

        public Transform tuto;
        public static Transform Tuto;
        public TextMeshProUGUI text;
        public static TextMeshProUGUI Text;
        public Image trans;
        public static Image Transition;
        public Transform Background;
        public static Transform background;

        public static List<(Area, Vector2Int)> recursion;

        void Awake()
        {
            Text = text;
            Transition = trans;
            Tuto = tuto;
            background = Background;

            levels.Setup();
            maps.Setup();

            recursion = new List<(Area, Vector2Int)>();
            Main.Win += win;
            Main.Render += b => renderManager.Render(ref Main.grid, ref Main.underGrid, Main.moves, 1, b);
            Main.RenderTime += () => renderManager.Render(ref Main.grid, ref Main.underGrid, Main.moves, -1);
            Main.RenderReset += () => renderManager.RenderReset(Main.grid, Main.underGrid);
            Main.RenderUnder += () => renderManager.RenderUnder(ref Main.grid, ref Main.underGrid);
            Main.bullet = renderManager.Shoot;
            Main.Enter += a =>
            {
                var v = Main.grid.ToIEnumerable()
                            .Select(x => new TileStack(
                                x.stack
                                    .Where(x => !x.Value.isReward)
                                    .ToDictionary()))
                            .ToArray2D(Main.grid.GetLength(0));

                Main.map.Update(new Floor(new Level(
                        ref v, ref Main.underGrid),
                    new(Main.map.currentFloor.Value.areas)).ToString());
                Next(Main.map.Next(), a);
            };

            Main.map = new Map(
                !string.IsNullOrEmpty(sample) ?
                    sample :
                    maps.instance.temp is not null ?
                        maps.instance.temp.Value.lvl :
                        !string.IsNullOrEmpty(levels.instance.overworld) ?
                            levels.instance.overworld :
                            throw new Exception("launched game with no level")
            );

            Next(Main.map.Next(), Main.map.Root);
        }

        public static void Next(in Floor floor, in Area area, bool render = true) 
        {
            Main.stack = new ();

            Main.portals = new (area.portals);
            PortalGraphGraphic.Instance.Draw(Main.portals);
            Main.grid = floor.level.GetObjs(area); 
            Main.underGrid = floor.level.GetUnder(area);
            
            Main.grid = Main.grid.ToIEnumerable()
                .Zip(Main.underGrid.ToIEnumerable(), (a, b) => 
                    b.lvlId > 0? 
                        Main.map.currentFloor.Value.areas[b.lvlId].Map(x => 
                            x.completed? 
                                new TileStack(a.stack.Append(new KeyValuePair<int, Tile>(0, x.reward)).ToDictionary()) : // slightly bad but avoids closure
                                a) : 
                        a)
                .ToArray2D(Main.grid.GetLength(0));

            controller.mobileCam = floor.areas.Count != 0;
            
            Main.area = area;

            Main.equiped = new List<Portal>();
            Main.selectedPortal = 0;

            Main.DontShow = new List<(Vector2Int, Vector2Int)>();
            Main.cancelBullets = new List<Action>();

            Main.prevSatisfied = new Vector2Int[0];

            Main.moves = new Movement[0];

            recursion.Add((area, (1, 1).v()));

            Main.stackPos = -1;
            Main.pushStack();

            foreach (Transform t in Tuto.GetChildren())
                t.gameObject.SetActive(false);
                
            Tuto.Find(area.name)?.gameObject.SetActive(true);

            Text.text = area.name;
            fadeTitle();

            // keep old screen

            renderManager.Setup(ref Main.grid, ref Main.underGrid, false); // keep trans and fade in

            Main.Render.Invoke(false);

            UnityExtensions.MainCamera.transform.position = (Main.grid.GetLength(0) * 2, Main.grid.GetLength(1) * 2, -100).v();
            UnityExtensions.MainCamera.orthographicSize = Mathf.Max(Main.grid.GetLength(0), UnityExtensions.MainCamera.aspect * Main.grid.GetLength(1)) + 2;

            background.localScale = (Main.grid.GetLength(0) * 4, Main.grid.GetLength(1) * 4, 1).v();
            background.localPosition = (Main.grid.GetLength(0) * 2, Main.grid.GetLength(1) * 2, 1).v();
        }

        public static async void win() 
        {
            controller.Disable();

            SoundManager.play("win");

            Back();

            await transition(.02f);

            if (!maps.instance.temp.HasValue) 
            {
                // smh put the player on the last pos (by saving before lvl enter) (done)
                
                controller.Enable();

                transition(-.02f);
            }
        }

        public static void Back() 
        {
            if (recursion.Count < 2)
            {
                if (maps.instance.temp.HasValue)
                    SceneManager.LoadScene("level editor");
            } 
            else 
            {
                Next(Main.map.Prev(), recursion[^1].Item1);
                recursion.RemoveAt(recursion.Count - 1);
            }
        }

        public static async Task fadeTitle() 
        {
            for (int i = 50 - 1; i >= 0; i--) 
            {
                Text.color = new Color(Text.color.r, Text.color.g, Text.color.b, i / 50f);
                await .05.Seconds();
            }
        }

        public static async Task transition(float speed) 
        {
            for (int i = 0; i < 50; i++) 
            {
                Transition.color = new Color(Transition.color.r, Transition.color.g, Transition.color.b, Transition.color.a + speed);
                await speed.Seconds();
            }
        }
    }
}
