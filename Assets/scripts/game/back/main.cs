using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using sfx;
using System.Text;

namespace portalBan
{
    /* SOLUTION FINDER
    
        NEKO PFP

        edge case : pusher gets pulled 
        FINALE : have a set of secret rules for satisfaction, and reveal them at the end (all pushes need to be orthogonal to another (except if theyre alone), same for pull but diagonal, and maybe smthg for black and white)
        maybe have the last puzzle somwhat accessible from the start, but stupidly hard + hidden rules
        red herrings
        lvl ideas : pipes (parallel worlds where walls and emptys are switched), parallels : entering a portal puts u in a second place, 2player stuff, looping, patrick's parabox,
        normal soko w/ 1-ways, pull and the like 
    */
    public static partial class Main
    {
        public static Dictionary<int, PortalType> portals;

        public static TileStack[,] grid;
        public static List<(TileStack[,], Portal[], Movement[])> stack;
        public static int stackPos;
        public static UnderTile[,] underGrid; 

        public static Action<bool> Render;
        public static Action<Area> Enter;
        public static Action RenderTime, RenderUnder, RenderReset;
        public static Func<Vector2Int, Vector2Int, Vector2Int, Color, Action, Action> bullet; 

        public static List<Action> cancelBullets;

        public static Action Win;

        public static Vector2Int[] prevSatisfied;

        public static Movement[] moves;

        public static int selectedPortal;
        public static List<Portal> equiped;

        public static bool playerGoalFlash, canWin;

        public static List<(Vector2Int, Vector2Int)> DontShow;

        public static Map map;
        public static Area area;

        public static void pushStack() 
        {
            stackPos ++;

            if (stackPos < stack.Count)
                stack.RemoveRange(stackPos, stack.Count - stackPos);

            stack.Add((grid.clone(), equiped.ToArray(), moves.ToArray()));
        }

        public static void undo() 
        {
            stackPos --;

            if (stackPos < 0) 
            {
                stackPos = 0;
                return;
            }

            grid = stack[stackPos].Item1.clone();
            equiped = new List<Portal>(stack[stackPos].Item2);
            moves = stack[stackPos + 1].Item3.Select(m => new Movement(-m.start.next, -m.end.next)).ToArray();

            RenderTime.Invoke();

            SoundManager.play("undo");
        }

        public static void redo() 
        {
            if (stackPos >= stack.Count - 1)
                return;

            stackPos ++;
           
            grid = stack[stackPos].Item1.clone();
            equiped = new List<Portal>(stack[stackPos].Item2);
            moves = stack[stackPos].Item3;

            RenderTime.Invoke();

            SoundManager.play("redo");
        }

        public static void reset()
        {
            TileStack[,] g = grid.clone();

            grid = map.currentFloor.Value.level.GetObjs(area);
            underGrid = map.currentFloor.Value.level.GetUnder(area);
            equiped = new List<Portal>();

            pushStack();

            RenderReset.Invoke();
            RenderUnder.Invoke();

            SoundManager.play("reset");
        }

        public static bool OnPlayerShoot(Vector2Int dir, in Portal portal)
        {
            bool b = false;

            cancelBullets.ForEach(x => x());

            foreach (Vector3Int v in GetPlayers()) 
            {
                Vector2Int current = v.V2() + dir, basePos = current;
                TileStack target = getT(current);
                TileStack portals;

                SoundManager.play("shoot");

                do
                {
                    if (target.stack.Count != 0 && (portals = new(target.stack.Where(T => T.Value.faces[-dir].CurrentPortal.IsPortal()).ToDictionary())).stack.Count != 0) 
                    {
                        Portal p = new(portals.stack[0].faces[-dir].CurrentPortal.type);
                        Movement m = GetAll(p)[0];
                        current = m.start.pos.V2();
                        dir = getT(m.start.pos).getDirOf(p)[0];
                    }

                    current += dir;
                    target = getT(current);

                    // check for infinity
                }
                while (target.stack.Count == 0 || target.stack.All(T => T.Value.faces[-dir].IsEnterable));

                int i = 0;
                foreach (Tile t in target.stack.Values) 
                {
                    if (t.faces[-dir].IsPortalable && t.faces[-dir].CurrentPortal.IsNull()) 
                    {
                        Face setPortal(in Face f, in Portal portal) =>
                            new(f.IsPushable, f.IsPullable, f.IsPortalable, f.IsEnterable, portal);

                        setT((current.x, current.y, i).v(), new Tile(t.isPlayer, 
                            -dir switch
                            {
                                (0 , 1) => new TileFaces(setPortal(t.faces.Up, portal),          t.faces.Right         ,          t.faces.Down         ,          t.faces.Left         ),
                                (1 , 0) => new TileFaces(          t.faces.Up         ,setPortal(t.faces.Right, portal),          t.faces.Down         ,          t.faces.Left         ),
                                (0 ,-1) => new TileFaces(          t.faces.Up         ,          t.faces.Right         ,setPortal(t.faces.Down, portal),          t.faces.Left         ),
                                (-1, 0) => new TileFaces(          t.faces.Up         ,          t.faces.Right         ,          t.faces.Down         ,setPortal(t.faces.Left, portal)),
                                _ => throw new ArgumentOutOfRangeException(nameof(dir))
                            }));

                        b = true;

                        SoundManager.play("portalOpen");
                    }
                    
                    i ++;
                }

                DontShow.Add((current, -dir));

                cancelBullets.Add(bullet(basePos * 4 + (2, 2).v() + dir * 2, dir, current * 4 + (2, 2).v() - dir * 2, Main.portals[portal.type].color, () => 
                {
                    DontShow.Remove((current, -dir));
                    Render.Invoke(false);
                }));
            }

            if (b) 
            {
                pushStack();

                Render.Invoke(false);

                return true;
            }

            return false;
        }

        public static void OnPlayerMove(Vector2Int dir) 
        {
            cancelBullets.ForEach(x => x());
            cancelBullets.Clear();

            TileStack[,] newGrid = grid.clone();

            bool result = MoveResolver.Try(GetPlayers().Select(v => Movement.Simple(v, dir)).ToList(), out Movement[] anims, ref newGrid, out Sfx[] sounds);
            
            bool playMoves = sounds.All(x => x == Sfx.Move);

            foreach (var s in sounds/*.PrintAll()*/)
                if (playMoves || s != Sfx.Move)
                    SoundManager.play(s); 

            if (!result)
                return;

            grid = newGrid;
            moves = anims;

            bool c = false;
            foreach (Vector3Int v in GetPlayers()) 
            {
                UnderTile u = getU(v.V2());
                if (u.StartingPortal.IsPortal()) 
                {
                    equiped.Add(u.StartingPortal);
                    setU(v.V2(), new UnderTile(Portal.New, u.IsGoal, u.IsPlayerGoal, u.lvlId));
                    c = true;

                    SoundManager.play("pickup");
                }
            }
            
            pushStack();
            
            if (c)
                RenderUnder.Invoke();

            Render.Invoke(true);

            canWin = winning();
        }

        public static void OnEnter() 
        {
            int id = GetPlayers().Select(x => getU(x.V2()).lvlId).Where(x => x > 0).SingleOrDefault();

            Debug.Log(map.currentFloor);

            if (id > 0)
                Enter.Invoke(map.currentFloor.Value.areas[id]);// if player is underTile lvlId, enter gamesetupper.subAreas[underTile.lvlId], otherwise,
            else
                OnTryWin();
        }

        public static void OnTryWin() 
        {
            if (canWin)
            {
                var Area = new Area(area.name, area.Min, area.Max, true, area.reward, area.portals);
                map.UpdateArea(map.Get(map.currentId-1).areas.FindIndex(x => x.Value == area), Area);
                
                Win.Invoke();
            }
        }

        public static ref TileStack getT(in Vector2Int pos) => 
            ref grid[pos.x, pos.y];
        public static Tile getT(in Vector3Int pos) => 
            grid[pos.x, pos.y].stack[pos.z];

        public static ref UnderTile getU(in Vector2Int pos) => 
            ref underGrid[pos.x, pos.y];

        public static void setT(in Vector2Int pos, in TileStack t) => 
            grid[pos.x, pos.y] = new TileStack(t);
        public static void setT(in Vector2Int pos, in Tile t) => 
            grid[pos.x, pos.y].stack.Add(grid[pos.x, pos.y].stack.FirstAvailableIndex(), t);
        public static void setT(in Vector3Int pos, in Tile t) => 
            grid[pos.x, pos.y].stack[pos.z] = t;

        public static void setU(in Vector2Int pos, in UnderTile u) => 
            underGrid[pos.x, pos.y] = u;

        private static void removeT(in Vector3Int pos) =>
            grid[pos.x, pos.y].stack.Remove(pos.z);

        public static List<Movement> GetAll(Portal p) 
        {
            List<Movement> l = new List<Movement>();

            for (int x = 0; x < grid.GetLength(0); x++)
                for (int y = 0; y < grid.GetLength(1); y ++)
                    foreach (KeyValuePair<int, Tile> t in grid[x, y].stack.Where(T => T.Value.hasPortal(p)))
                        foreach (Vector2Int v in t.Value.getDirOf(p))
                            l.Add(Movement.Simple((x, y, t.Key).v(), v));

            return l;
        }

        public static List<Vector3Int> GetPlayers() 
        {
            List<Vector3Int> l = new List<Vector3Int>();

            for (int x = 0; x < grid.GetLength(0); x ++)
                for (int y = 0; y < grid.GetLength(1); y ++)
                    foreach (int i in grid[x, y].stack.Where(t => t.Value.isPlayer).Select(x => x.Key))
                        l.Add((x, y, i).v());

            return l;
        }

        public static bool winning() 
        {
            bool allSatisfied = true;
            playerGoalFlash = true;

            List<Vector2Int> satisfied = new();

            for (int x = 0; x < grid.GetLength(0); x++)
                for (int y = 0; y < grid.GetLength(1); y ++)
                    if (underGrid[x, y].IsGoal || underGrid[x, y].IsPlayerGoal) 
                    {
                        if (!underGrid[x, y].IsSatisfied(grid[x, y].stack.Values.ToArray())) 
                        {
                            allSatisfied = false;

                            if (underGrid[x, y].IsGoal)
                                playerGoalFlash = false;
                        } 
                        else
                            satisfied.Add((x, y).v());
                    }
            
            if (!allSatisfied) 
                foreach (var v in satisfied)
                    if (!prevSatisfied.Contains(v))
                        SoundManager.play(underGrid[v.x, v.y].IsPlayerGoal? "playerGoal" : "goal");
                        
            prevSatisfied = satisfied.ToArray();

            return allSatisfied;
        }

        public static Vector2Int GetRandomPlayerGoal()
        {
            List<Vector2Int> poses = new();

            foreach (int x in ..grid.GetLength(0))
                foreach (int y in ..grid.GetLength(1))
                    if (underGrid[x, y].IsPlayerGoal)
                        poses.Add((x, y).v());

            if (poses.Count == 0)
                return (-1, -1).v();
                
            return poses[UnityEngine.Random.Range(0, poses.Count)];
        }

        public static void SkipLvl()
        {
            canWin = true;
            OnTryWin();
        }
    }
}