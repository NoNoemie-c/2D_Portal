using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using sfx;
using System.Text;

namespace portalBan 
{
    public static class Main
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

        /* SOLUTION FINDER

         NEKO PFP

         edge case : pusher gets pulled 
         FINALE : have a set of secret rules for satisfaction, and reveal them at the end (all pushes need to be orthogonal to another (except if theyre alone), same for pull but diagonal, and maybe smthg for black and white)
         maybe have the last puzzle somwhat accessible from the start, but stupidly hard + hidden rules
         red herrings
         lvl ideas : pipes (parallel worlds where walls and emptys are switched), parallels : entering a portal puts u in a second place, 2player stuff, looping, patrick's parabox,
         normal soko w/ 1-ways, pull and the like 
        */

        // most of these classes should be ref structs for stackallocation (instead of classes, use function injection, and instantiate 1 of each type, then copy each as needed)
        //silde go meh again (yay)
        // aider aux toilettes, couches, chaumiere, cuisinieres, fosse sceptique
        public static class MoveResolver
        {
            private static BinaryTree<possibility> possibilities;
            private static bool[] current;
            private static Movement[] anims;
            private static TileStack[,] grid;
            private static Dictionary<(int, Movement), bool> outcomes;

            private class possibility 
            {
                #region dependency
                public abstract class dependency
                {
                    public Movement move;
                    public dependency next => Clone().Do(x => x.move = x.move.next);
                    public List<Wrapper<dependency>> conditions;
                    public bool implied = false;

                    public abstract bool isValid();
                    public abstract dependency Clone();
                    public abstract dependency Clone(Func<Wrapper<dependency>, Wrapper<dependency>> f);
                    public abstract dependency Clone(Action<dependency> a);
                    public abstract bool isFinishedValid();

                    public void putIn(List<List<Movement>> l, int depth) 
                    {
                        while (l.Count <= depth)
                            l.Add(new List<Movement>());

                        if (this is not orDependency)
                            l[depth].Add(move);

                        if (!implied)
                            conditions.ForEach(w => w.content.putIn(l, depth + (this is orDependency? 0 : 1)));
                    }

                    public static dependency operator -(dependency d) =>
                        d.Clone().Do(x => x.move = -x.move);
                }

                public sealed class andDependency : dependency
                {
                    public andDependency(in Movement move, List<Wrapper<dependency>> conditions) =>
                        (this.move, this.conditions) = (move, new List<Wrapper<dependency>>(conditions.Contains(null)? 
                            throw new NullReferenceException("tried to put a null in andDependency constuctor") : conditions));
                    public andDependency(in Movement move) =>
                        (this.move, this.conditions) = (move, new List<Wrapper<dependency>>());

                    public override bool isValid() =>
                        conditions.All(x => x is null? throw new NullReferenceException("conds == nul ? wtf") : x.content.isValid());

                    public override dependency Clone(Func<Wrapper<dependency>, Wrapper<dependency>> f) => 
                        new andDependency(move, conditions.Select(x => 
                            f(new Wrapper<dependency>(x.content.Clone(f)))).ToList());
                    public override dependency Clone(Action<dependency> a) 
                    {
                        var d = Clone();
                        a(d);
                        return d;
                    }
                    public override dependency Clone() => 
                        new andDependency(move, conditions.Select(x =>
                            new Wrapper<dependency>(x.content.Clone())).ToList());

                    public override bool isFinishedValid() =>
                        conditions.All(x => x.content.isFinishedValid());

                    public override string ToString() 
                    {
                        string s = $"{move} and:{{";

                        s += conditions.Select(x => $"{x.content}, ").Aggregate();

                        if (conditions.Count > 0)
                            s = s[..^2];

                        return s + $"}} {isValid()}";
                    }
                }

                public sealed class orDependency : dependency
                {
                    public orDependency(List<Wrapper<dependency>> conditions) =>
                        (this.move, this.conditions) = (Movement.zero, new List<Wrapper<dependency>>(conditions.Contains(null)? 
                            throw new NullReferenceException("tried to put a null in orDependency constuctor") : conditions));
                    
                    public override bool isValid() =>
                        conditions.Any(x => x.content.isValid());

                    public override dependency Clone(Func<Wrapper<dependency>, Wrapper<dependency>> f) => 
                        new orDependency(conditions.Select(x => 
                            f(new Wrapper<dependency>(x.content.Clone(f)))).ToList());
                    public override dependency Clone(Action<dependency> a) 
                    {
                        var d = Clone();
                        a(d);
                        return d;
                    }
                    public override dependency Clone() => 
                        new orDependency(conditions.Select(x =>
                            new Wrapper<dependency>(x.content.Clone())).ToList());

                    public override bool isFinishedValid() =>
                        conditions.Count == 0 || conditions.Any(x => x.content.isFinishedValid());

                    public override string ToString() 
                    {
                        string s = $"{move} or:{{";

                        s += conditions.Select(x => $"{x.content}, ").Aggregate();

                        if (conditions.Count > 0)
                            s = s[..^2];

                        return s + $"}} {isValid()}";
                    }
                }

                public sealed class invalidMove : dependency
                {
                    public invalidMove() =>
                        move = Movement.zero;

                    public override dependency Clone(Func<Wrapper<dependency>, Wrapper<dependency>> f) => 
                        this;
                    public override dependency Clone(Action<dependency> f) => 
                        this;
                    public override dependency Clone() => 
                        this;

                    public override bool isValid() =>
                        false;

                    public override bool isFinishedValid() =>
                        false;

                    public override string ToString() => 
                        " ! ";
                }
                #endregion dependency

                public TileStack[,] tempGrid;
                public List<Wrapper<dependency>> moves;
                public List<Wrapper<dependency>> rootMoves;

                public Wrapper<dependency> validator;

                public List<string> soundQueue;

                private List<Movement> anims;

                #region utility
                private void moveT(in Movement m, bool anim = false) 
                {
                    setT(m.end.next.pos.V2(), getT(m.start.pos).rotate(m.rotation));

                    Debug.Log($"{(anim? "anim" : "tempMove")} : {m}");
                    removeT(m.start.pos);

                    if (anim)
                        anims.Add(m);
                }
                
                private void setT(in Vector2Int pos, in Tile t) => 
                    tempGrid[pos.x, pos.y].stack.Add(tempGrid[pos.x, pos.y].stack.FirstAvailableIndex(), t);

                private void removeT(in Vector3Int pos) =>
                    tempGrid[pos.x, pos.y].stack.Remove(pos.z);

                private ref TileStack getTList(in Vector2Int pos) => 
                    ref tempGrid[pos.x, pos.y];
                private Tile getT(Vector3Int pos) => 
                    tempGrid[pos.x, pos.y].stack[pos.z];
                    
                private List<Movement> GetAll(Portal p) 
                {
                    var result = new List<Movement>();

                    foreach (int x in ..tempGrid.GetLength(0))
                        foreach (int y in ..tempGrid.GetLength(1))
                            foreach (var t in tempGrid[x, y].stack.Where(T => T.Value.hasPortal(p))) 
                                foreach (Vector2Int v in t.Value.getDirOf(p))
                                    result.Add(Movement.Simple((x, y, t.Key).v(), v));
                                    
                    return result;
                }

                private void Enter(Wrapper<dependency> prev, Movement m, string sfx, out Wrapper<dependency> d) 
                {
                    d = new(new andDependency(m));

                    Debug.Log($"Entering {m}");
                    
                    if (!getT(m.end.pos).faces[-m.end.dir].IsPushable)
                        return;

                    var next = default(Wrapper<dependency>);

                    var other = new possibility(); // note : slide only covers 1 stacks
                    other.tempGrid = this.tempGrid.clone();
                    other.rootMoves = this.rootMoves.Select( slide ).ToList();// this : m, other : slide (m.start, -m.end)
                    Wrapper<dependency> slide(Wrapper<dependency> x) =>
                        x == prev? 
                            next = new Wrapper<dependency>(x.content.Clone(x => {
                                x.move = m.start & new Move(m.end.pos, (0, 0).v());
                                x.conditions = new List<Wrapper<dependency>>{new(new andDependency(Movement.Simple(-m.end)))};}).Print()) : 
                            new Wrapper<dependency>(x.content.Clone( slide ));
                    IEnumerable<Wrapper<dependency>> getAllLeaves(Wrapper<dependency> x) =>
                        x.content.conditions.Count == 0?
                            new Wrapper<dependency>[]{x} :
                            x.content.conditions.SelectMany( getAllLeaves );
                    other.moves = other.rootMoves.Where(x => x.content.isValid()).SelectMany( getAllLeaves ).ToList();// moves are the valid() leaves of rootMoves
                    other.validator = next;
                    other.soundQueue = new(soundQueue);
                    other.soundQueue.Add("slide");

                    ExpandTree(this, other); // slide
                    
                    soundQueue.Add(sfx);
                }

                private void Eat(Wrapper<dependency> prev, Movement m, string sfx, out Wrapper<dependency> d) 
                {
                    d = new(new andDependency(m));

                    Debug.Log($"Entering {m}");
                    
                    if (!getT(m.end.pos).faces[-m.end.dir].IsPushable)
                        return;

                    var next = default(Wrapper<dependency>);

                    var other = new possibility(); // note : slide only covers 1 stacks
                    other.tempGrid = this.tempGrid.clone();
                    other.rootMoves = this.rootMoves.Select( slide ).ToList();// this : m, other : slide (m.start, -m.end)
                    Wrapper<dependency> slide(Wrapper<dependency> x) =>
                        x == prev? 
                            next = new Wrapper<dependency>(x.content.Clone(x => {
                                x.move = m.start & new Move(m.end.pos, (0, 0).v());
                                x.conditions = new List<Wrapper<dependency>>{new(new andDependency(Movement.Simple(-m.end)))};})) : 
                            new Wrapper<dependency>(x.content.Clone( slide ));
                    IEnumerable<Wrapper<dependency>> getAllLeaves(Wrapper<dependency> x) =>
                        x.content.conditions.Count == 0?
                            new Wrapper<dependency>[]{x} :
                            x.content.conditions.SelectMany( getAllLeaves );
                    other.moves = other.rootMoves.Where(x => x.content.isValid()).SelectMany( getAllLeaves ).ToList();// moves are the valid() leaves of rootMoves
                    other.validator = next;
                    other.soundQueue = new(soundQueue);
                    other.soundQueue.Add("slide");

                    ExpandTree(this, other); // slide
                    
                    soundQueue.Add(sfx);
                }
                #endregion utility

                private bool MoveTo(Wrapper<dependency> dep, out Wrapper<dependency> output)
                {
                    Movement m = dep.content.move;
                    output = new Wrapper<dependency>(dep.content);

                    if (!tempGrid.validId(m.end.next.pos.V2()))
                        goto invalid;

                    Debug.Log($"MoveTo on {m}");

                    if (m.end.dir == (0, 0).v())
                    {
                        if (getTList(m.end.pos.V2()).stack.Count == 0)
                            // under exit, so try pulling thru portal
                            goto pullThenTrue;

                        // blocked under exit
                        goto invalid;
                    }

                    Tile startTile = getT(m.start.pos);
                    var nextTiles = getTList(m.end.next.pos.V2());
                    Dictionary<int, Face> f = nextTiles.AllFacesInDir(m);

                    if (nextTiles.stack.Count == 0 || startTile.faces[m.start.dir].IsEnterable || f.All(f1 => f1.Value.IsEnterable))
                        // pull
                        goto pullThenTrue;
                    
                    if (f.All(f0 => f0.Value.IsPushable))
                    {
                        // push
                        for (int i = 0; i < nextTiles.stack.Count; i++)
                        {
                            output.content.conditions.Add(
                                new(new andDependency(Movement.Simple((m.end.next.pos.x, m.end.next.pos.y, i).v(), m.end.dir))));

                            soundQueue.Add("push");
                        }
                            
                        // pull
                        goto pullThenTrue;
                    }

                    // total failure -> blocked
                    goto invalid;

                    invalid:
                        output.content.conditions.Add(new(new invalidMove()));

                        Debug.Log($"MoveTo failed : {output}");

                        soundQueue.Add("blocked");

                        return false;

                    pullThenTrue:
                        if (tempGrid.validId(m.start.prev.pos.V2()))
                            foreach (int i in getTList(m.start.prev.pos.V2()).stack.Where(t3 => t3.Value.faces[m.start.dir].IsPullable).Select(x => x.Key))
                            {
                                rootMoves.Add(new(new andDependency(
                                        Movement.Simple((m.prev.start.pos.x, m.prev.start.pos.y, i).v(), m.start.prev.dir), 
                                        new List<Wrapper<dependency>> { output }
                                    ).Do(x => x.implied = true)));

                                soundQueue.Add("pull");
                            }

                        Debug.Log($"MoveTo worked : {output}");

                        if (getT(m.start.pos).isPlayer)
                            soundQueue.Add("move"); 

                        return true;
                }

                private Wrapper<dependency> checkForPortal(Wrapper<dependency> dep) // doesn't properly work when multiple protal at once (i have no idea whta this comment refers to lol)
                { 
                    if (dep.content is orDependency)
                    {
                        dep.content.conditions = dep.content.conditions.Select( checkForPortal ).ToList();
                        return dep;
                    }

                    orDependency output = new orDependency(new List<Wrapper<dependency>>());

                    Movement m = dep.content.move;

                    TileStack nextTiles = getTList(m.end.next.pos.V2());
                    Dictionary<int, Face> nextFaces = nextTiles.AllFacesInDir(m);

                    Tile tile = getT(m.start.pos);
                    Face face = tile.faces[m.start.dir];

                    // remote enter / eat

                    if ( nextFaces.Values.Any(F => F.CurrentPortal.canBeSimpleEntered()) ||  face.CurrentPortal.canBeSimpleEntered())  // eat / enter
                    {
                        possibility other = new possibility();
                        var next = default(Wrapper<dependency>);
                        other.tempGrid = this.tempGrid.clone();
                        other.moves = new List<Wrapper<dependency>>();
                        other.rootMoves = this.rootMoves.Select( pushThru ).ToList();
                        Wrapper<dependency> pushThru(Wrapper<dependency> x) => 
                            x == dep? 
                                next = new Wrapper<dependency>(x.content.Clone(x => {
                                    x.move = Movement.Simple(x.move.start);
                                    x.conditions = new List<Wrapper<dependency>>{new(new andDependency(Movement.Simple(x.move.start.next)))}; })) : 
                                new Wrapper<dependency>(x.content.Clone( pushThru )); // this : m, other : coupled m (Movement.Simple(m.start))
                        IEnumerable<Wrapper<dependency>> getAllLeaves(Wrapper<dependency> x) 
                        {
                            if (x.content.conditions.Count == 0)
                                return new List<Wrapper<dependency>>{x};

                            return x.content.conditions.SelectMany( getAllLeaves );
                        };
                        other.moves = other.rootMoves.Where(x => x.content.isValid()).SelectMany( getAllLeaves ).ToList();// moves are the valid() leaves of rootMoves
                        other.validator = next;
                        other.soundQueue = new(soundQueue);
                        other.soundQueue.Add("blockedPortal");

                        ExpandTree(this, other); // complete portal failure
                    } 
            
                    // hard enter / eat in the failure branch

                    // enter
                    foreach (Face F in nextFaces.Values) 
                    {
                        if (F.CurrentPortal.canBeSimpleEntered()) 
                        {
                            List<Wrapper<dependency>> D = new List<Wrapper<dependency>>();

                            foreach (Movement M in GetAll(portals[F.CurrentPortal.type].Enter())) 
                            {
                                Enter(dep, m.start & M.end, "enter", out Wrapper<dependency> d);
                                D.Add(d);
                            }
                                    
                            if (D.Count != 0) 
                                output.conditions = D;
                        }
                    }
                    if (output.conditions.Count > 0) 
                    {
                        Debug.Log(dep.content + " enter to " + output);
                        dep.content = output;
                        return dep; // for now, cant eat and enter simultaneously
                    }

                    // eat
                    // smh reset output for both enter and eat at once
                    if (face.CurrentPortal.canBeSimpleEntered() && nextTiles.stack.Count > 0) 
                    {
                        if (!nextTiles.stack.Values.All(t3 => t3.faces[-m.end.dir].IsPushable || t3.faces[-m.end.dir].IsPullable)) 
                            return dep;
                        
                        List<Wrapper<dependency>> D = new List<Wrapper<dependency>>();

                        foreach (Movement M in GetAll(portals[face.CurrentPortal.type].Enter())) 
                        {
                            Eat(dep, -m.start.next & M.end, "eat", out Wrapper<dependency> d);
                            D.Add(d);
                        }
                                
                        output.conditions.AddRange(D);
                    }
                    if (output.conditions.Count > 0) 
                    {
                        Debug.Log(dep.content + " eat to " + output);
                        Wrapper<dependency> w = new Wrapper<dependency>(output);
                        dep.content.conditions.Add(w);
                        return w;
                    }

                    return dep;
                }

                public bool Try(out string[] sounds) 
                {
                    anims = new();

                    sounds = new string[0];
                    var This = this;
                    moves = moves.Where(move => // filter players moving one after the other
                    {
                        Wrapper<dependency> w = This.moves.Find(x => /*x.content.move != move.content.move && */x.content.move.start.pos.V2() == move.content.move.end.next.pos.V2());

                        if (w is not null)
                        {
                            move.content.conditions.Add(w);
                            // moveT(move);

                            return false;
                        }

                        return true;
                    }).PrintAll(s => $"trying: [{s}]").ToList();
                    
                    List<Wrapper<dependency>> newMoves = new(moves);

                    while (moves.Count > 0) 
                    {
                        // create the list
                        IEnumerable<Wrapper<dependency>> unOr(Wrapper<dependency> w) =>
                            w.content is orDependency? 
                                w.content.conditions.SelectMany( unOr ) : 
                                new Wrapper<dependency>[]{w};
                                
                        moves = newMoves.Select( checkForPortal ).ToList();
                        while (!moves.SequenceEqual(newMoves)) // if stackOverflow => epsilon
                        {
                            newMoves = new(moves);
                            moves = moves.Select( checkForPortal ).ToList();
                        }
                        moves = moves.SelectMany( unOr ).ToList();

                        newMoves.Clear();
                        for (int i = 0; i < moves.Count; i++) 
                        {
                            if (MoveTo(moves[i], out Wrapper<dependency> M) && M.content.isValid())
                                newMoves.AddRange((M.content is orDependency)? M.content.conditions.SelectMany(x => x.content.conditions) : M.content.conditions);    
                        
                            if (M.content is orDependency) 
                            {
                                moves.RemoveAt(i);
                                moves.AddRange(M.content.conditions);
                            } 
                            else
                                moves[i] = M;
                        }
                        
                        // destroy invalid moves
                        List<int> toRemove = new List<int>();
                        for (int i = 0; i < moves.Count; i++) 
                        {
                            if (toRemove.Contains(i))
                                continue;

                            if (moves[i].content.isValid())
                                for (int j = 0; j < moves.Count; j++) 
                                {
                                    if (i == j || toRemove.Contains(j))
                                        continue;

                                    if (moves[i].content.move.end.next.pos == moves[j].content.move.end.next.pos && moves[i].content.move.end.pos != moves[j].content.move.end.pos) 
                                    {
                                        toRemove.Add(j);
                                        moves[i].content.conditions.Add(new(new invalidMove()));
                                        toRemove = toRemove.AppendSingle(i).ToList();
                                        moves[j].content.conditions.Add(new(new invalidMove()));
                                    }
                                }
                            else
                                toRemove.Add(i);
                        }
                        foreach (int i in toRemove)
                            moves.RemoveAt(i);

                        // destroy invalid newMoves
                        toRemove.Clear();
                        for (int i = 0; i < newMoves.Count; i++) 
                        {
                            if (toRemove.Contains(i))
                                continue;

                            if (newMoves[i].content.isValid())
                                for (int j = 0; j < newMoves.Count; j++) 
                                {
                                    if (i == j || toRemove.Contains(j))
                                        continue;

                                    if (newMoves[i].content.move.end.next.pos == newMoves[j].content.move.end.next.pos && newMoves[i].content.move.end.pos != newMoves[j].content.move.end.pos) 
                                    {
                                        toRemove.Add(j);
                                        toRemove = toRemove.AppendSingle(i).ToList();
                                    }
                                }
                            else
                                toRemove.Add(i);
                        }
                        foreach (int i in toRemove)
                            newMoves.RemoveAt(i);

                        // apply to the tempGrid
                        foreach (Wrapper<dependency> move in moves)
                            moveT(move.content.move);

                        // cycle detection
                        List<dependency> seen = new List<dependency>();
                        List<List<dependency>> results = new List<List<dependency>>();
                        void checkCycle(dependency D) 
                        {
                            if (seen.Contains(D)) 
                            {
                                results.Add(seen.SkipWhile(d => D == d).ToList());
                                return;
                            }

                            if (D is invalidMove)
                                return;

                            seen.Add(D);
                            
                            foreach (Wrapper<dependency> d in D.conditions)
                                checkCycle(d.content);

                            seen.Remove(D);
                        }

                        foreach (Wrapper<dependency> d in rootMoves)
                            checkCycle(d.content);

                        foreach (Wrapper<dependency> d in moves.Where(x => results.Any(X => X.Contains(x.content)))) // d.content.move = epsilon / infinity
                            moves.Remove(d); // infinite shenanigans !!!!!!!! 

                        if (moves.Count > 0)
                            moves.PrintAll(s => $"moves remaining: [{s}]");
                    }

                    tempGrid = grid.clone();
                    
                    List<List<Movement>> Out = new List<List<Movement>>();
                    foreach (Wrapper<dependency> w in rootMoves.Where(x => x.content.isFinishedValid()))
                        w.content.putIn(Out, 0);

                    Out.Reverse();

                    Debug.Log("endOfTry");

                    foreach (Movement move in Out.SelectMany(x => x))
                        moveT(move, true);

                    grid = tempGrid;
                    sounds = soundQueue.ToArray();
                    MoveResolver.anims = anims.ToArray();

                    return validator.content.isValid();
                }
            }

            private static void ExpandTree(possibility a, possibility b) 
            {
                possibilities[current].Add(a, b);
                current.PrintAll(x => x? "1" : "0", s => $"current when expanding: [{s}]");
                possibilities.GetLeavesId()
                    .PrintAll(x => x.Select(y => y? "1" : "0").DefaultIfEmpty("").Aggregate(), s => $"tree: [{s}]");
                current = current.Append(false).ToArray(); //hhhhmmmmmmmmmmmmmmmmmmmmmmmm
                current.PrintAll(x => x? "1" : "0", s => $"current now: [{s}]");
            }

            public static bool Try(List<Movement> m, out Movement[] Anims, ref TileStack[,] newGrid, out string[] sounds) 
            {
                Anims = null;

                var M = m.Select(x => new Wrapper<possibility.dependency>(new possibility.andDependency(x))).ToList();
                var moves = new List<Wrapper<possibility.dependency>>(M);
                possibilities = new BinaryTree<possibility>(new possibility
                {
                    tempGrid = newGrid.clone(),
                    moves = moves,
                    rootMoves = new (M),
                    validator = new (new possibility.orDependency(moves)),
                    soundQueue = new ()
                });

                current = new bool[0];

                TileStack[,] nGrid = newGrid.clone();

                string[] soundsCopy;

                bool Do() 
                {
                    grid = nGrid;
                    anims = new Movement[0];

                    current.PrintAll(x => x? "1" : "0", s => $"current before: [{s}]");

                    if (possibilities[current].content.Try(out soundsCopy))
                        return true;

                    current.PrintAll(x => x? "1" : "0", s => $"current after: [{s}]");
                    var ids = possibilities.GetLeavesId()
                        .PrintAll(x => x.Select(y => y? "1" : "0").DefaultIfEmpty("").Aggregate(), s => $"tree: [{s}]");

                    if (ids.Count() != 0 && !current.SequenceEqual(ids.Last()) && current.Length < 20) 
                    {
                        current = possibilities.NextLeafIndex(current).ToArray();
                        return Do();
                    }

                    return false;
                }
                
                bool b = Do();

                possibilities.Dispose();
                possibilities = null;
                sounds = soundsCopy;

                Anims = anims;
                newGrid = grid;

                return b;
            }
        }

    #region timeline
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
    #endregion timeline

    #region input
        public static bool OnPlayerShoot(Vector2Int dir, in Portal portal)
        {
            bool b = false, cond = true;

            cancelBullets.ForEach(x => x());

            foreach (Vector3Int v in GetPlayers()) 
            {
                Vector2Int current = v.V2() + dir, basePos = current;
                TileStack target = getT(current);
                TileStack portals;

                SoundManager.play("shoot");

                while (cond) {
                    if (target.stack.Count != 0 && (portals = new(target.stack.Where(T => T.Value.faces[-dir].CurrentPortal.IsPortal()).ToDictionary())).stack.Count != 0) 
                    {
                        Portal p = new Portal(portals.stack[0].faces[-dir].CurrentPortal.type);
                        Movement m = GetAll(p)[0];
                        current = m.start.pos.V2();
                        dir = getT(m.start.pos).getDirOf(p)[0];
                    }

                    current += dir;
                    target = getT(current);

                    cond = target.stack.Count == 0 || target.stack.All(T => T.Value.faces[-dir].IsEnterable);
                }

                int i = 0;
                foreach (Tile t in target.stack.Values) 
                {
                    if (t.faces[-dir].IsPortalable && t.faces[-dir].CurrentPortal.IsNull()) 
                    {
                        Face setPortal(in Face f, in Portal portal) =>
                            new Face(f.IsPushable, f.IsPullable, f.IsPortalable, f.IsEnterable, portal);

                        setT((current.x, current.y, i).v(), new Tile(t.isPlayer, 
                            -dir switch
                            {
                                (0 , 1) => new TileFaces(setPortal(t.faces.Up, portal),          t.faces.Right         ,          t.faces.Down         ,          t.faces.Left         ),
                                (1 , 0) => new TileFaces(          t.faces.Up         ,setPortal(t.faces.Right, portal),          t.faces.Down         ,          t.faces.Left         ),
                                (0 ,-1) => new TileFaces(          t.faces.Up         ,          t.faces.Right         ,setPortal(t.faces.Down, portal),          t.faces.Left         ),
                                (-1, 0) => new TileFaces(          t.faces.Up         ,          t.faces.Right         ,          t.faces.Down         ,setPortal(t.faces.Left, portal)),
                                _ => throw new IndexOutOfRangeException(nameof(dir))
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

            bool result = MoveResolver.Try(GetPlayers().Select(v => Movement.Simple(v, dir)).ToList(), out Movement[] anims, ref newGrid, out string[] sounds);
            
            bool playMoves = sounds.All(x => x == "move");

            foreach (var s in sounds/*.PrintAll()*/)
                if (playMoves || s != "move")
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
    #endregion input

    #region utility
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
        #endregion utility
    }
}