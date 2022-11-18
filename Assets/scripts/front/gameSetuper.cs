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
        [TextArea(20, 100)] public string sample;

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

            levels.instance = Resources.Load<levels>("levels");

            Main.Win.AddListener(win);

            recursion = new List<(Area, Vector2Int)>();

            Main.Render.AddListener(b => renderManager.Render(Main.grid, Main.underGrid, 1, b));
            Main.RenderTime.AddListener(() => renderManager.Render(Main.grid, Main.underGrid, -1));
            Main.RenderReset.AddListener(t => renderManager.RenderReset(Main.grid, t, Main.underGrid));
            Main.RenderUnder.AddListener(() => renderManager.RenderUnder(Main.grid, Main.underGrid));
            Main.bullet = renderManager.Shoot;
            Main.Enter.AddListener(a => 
            {
                Main.map.Update(new Floor(new Level(Main.grid, Main.underGrid), new(Main.map.currentFloor.Value.areas)).ToString()); 
                Next(Main.map.Next(), a);
            });

            if (sample is not null && sample != "")
            {
                Main.map = new Map(sample);
            }
            else if (levels.instance.temp.HasValue)
            {
                Main.map = new Map(levels.instance.temp.Value.lvl);
            }
            else
            {
                Main.map = new Map(levels.instance.overworld);
            }
            
            Next(Main.map.Next(), Main.map.Root);
        }

        public static void Next(Floor floor, Area area, bool render = true) 
        {
            print(area);

            Main.stack = new List<(Dictionary<int, Tile>[,], List<Portal>, List<Movement>)>();

            Main.portals = new(area.portals);
            Main.grid = floor.level.GetObjs(area);

            Main.underGrid = floor.level.GetUnder(area);
            Main.area = area;

            Main.equiped = new List<Portal>();
            Main.selectedPortal = 0;

            Main.DontShow = new List<(Vector2Int, Vector2Int)>();
            Main.cancelBullets = new List<Action>();

            Main.prevSatisfied = new List<Vector2Int>();

            Main.moves = new List<Movement>();

            recursion.Add((area, (1, 1).v()));

            Main.stackPos = -1;
            Main.pushStack();

            foreach (Transform t in Tuto.GetChildren())
                t.gameObject.SetActive(false);
                
            Tuto.Find($"level {area.name}")?.gameObject.SetActive(true);

            Text.text = area.name;
            fadeTitle();

            renderManager.Setup(Main.grid, Main.underGrid, renderManager.TileRendererPrefab);

            Main.Render.Invoke(false);

            Camera.main.transform.position = (Main.grid.GetLength(0) * 2, Main.grid.GetLength(1) * 2, -100).v();
            Camera.main.orthographicSize = Mathf.Max(Main.grid.GetLength(0), Camera.main.aspect * Main.grid.GetLength(1)) + 2;

            background.localScale = (Main.grid.GetLength(0) * 4, Main.grid.GetLength(1) * 4, 1).v();
            background.localPosition = (Main.grid.GetLength(0) * 2, Main.grid.GetLength(1) * 2, 1).v();
        }

        public static async void win() 
        {
            controller.Disable();

            SoundManager.play("win");

            await transition(.02f);

            if (!levels.instance.temp.HasValue) 
            {
                // smh put the player on the last pos (by saving before lvl enter) (done)
                
                controller.Enable();

                Task t = transition(-.02f);
            }  
            else 
                SceneManager.LoadScene("level editor");
        }

        public static void Back() 
        {
            if (recursion.Count < 2)
            {
                if (levels.instance.temp.HasValue)
                    SceneManager.LoadScene("level editor");
            } 
            else 
            {
                Next(Main.map.Prev(), recursion[recursion.Count - 1].Item1);
                recursion.RemoveAt(recursion.Count - 1);
            }
        }

        public static async void fadeTitle() 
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
                await .02.Seconds();
            }
        }
    }
}
