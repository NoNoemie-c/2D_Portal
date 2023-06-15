using System;
using UnityEngine;

namespace portalBan 
{
    public readonly struct Move // provide infinity and omega as a position
    {
        public readonly Vector3Int pos;
        public readonly Vector2Int dir;

        public enum Space : byte 
        {
            NORMAL,
            OMEGA,
            INFINITY
        } public readonly Space space;

        public static Move zero => new Move((0, 0, 0).v(), (0, 0).v()); 

        public Move next => new Move((pos.V2() + dir).V3(), dir, space);
        public Move prev => new Move((pos.V2() - dir).V3(), dir, space);
        public Move flat => new Move(pos.V2().V3(), dir,  space);

        public Move(in Vector3Int pos, in Vector2Int dir, in Space space = Space.NORMAL)
        {
            (this.pos, this.dir, this.space) = (pos, dir, space);

            if (Mathf.Abs(dir.x) + Mathf.Abs(dir.y) > 1)
                throw new ArgumentException(nameof(dir));
            
            if (pos.x < 0 || pos.y < 0 || pos.z < 0)
                throw new ArgumentException(nameof(pos));
        }
        
        public override string ToString() =>
            $"{pos.x} {pos.y} {pos.z} => {dir.x} {dir.y}{(space != Space.NORMAL? $" ({space})" : "")}";

        public static int Angle(in Move a, in Move b) =>
            Mathf.RoundToInt(Vector2.Angle(a.dir, b.dir) / 90) * 90;
        public static int Angle(in Movement m) =>
            Angle(m.start, m.end);

        public static Move operator +(in Move m) => 
            m.next;

        public static Move operator -(in Move m) => 
            new Move(m.pos, -m.dir);

        public static Move operator +(in Move l, in Move r) => 
            new Move(l.pos + r.pos, l.dir + r.dir);

        public static Move operator *(in Move m, int i) => 
            new Move(m.pos, m.dir * i);

        public static Movement operator & (in Move l, in Move r) => 
            new Movement(l, r);

        public static bool operator ==(in Move a, in Move b) => 
            a.pos == b.pos && a.dir == b.dir && a.space == b.space;

        public static bool operator !=(in Move a, in Move b) => 
            a.pos != b.pos || a.dir != b.dir || a.space != b.space;
    }

    public readonly struct Movement 
    {
        public readonly Move start, end;

        public static Movement zero => new Movement(Move.zero, Move.zero); 

        public Movement next => new Movement(end.next, end.next);
        public Movement prev => new Movement(start.prev, start.prev); 
        public Movement flat => new Movement(start.flat, end.flat); 
        public int rotation => Mathf.RoundToInt(Vector2.Angle(start.dir, end.dir) / 90); 

        public Movement(in Move start, in Move end) =>
            (this.start, this.end) = (start, end);

        public override string ToString() =>
            start != end? $"{start}; {end}": start.ToString();

        public static Movement Simple(in Move m) => 
            new Movement(m, m);
        public static Movement Simple(in Vector3Int pos, in Vector2Int dir) =>
            Simple(new Move(pos, dir));

        public static Movement operator -(in Movement m) =>
            new Movement(m.start, -m.end);

        public static bool operator ==(in Movement a, in Movement b) => 
            a.start == b.start && a.end == b.end;
        
        public static bool operator !=(in Movement a, in Movement b) => 
            a.start != b.start || a.end != b.end;

        public override bool Equals(object obj) =>
            obj is Movement && (Movement)obj == this;

        public bool isSimple() =>
            start == end;

        public override int GetHashCode() =>
            base.GetHashCode();
    }
}