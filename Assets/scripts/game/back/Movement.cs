using UnityEngine;

namespace portalBan 
{
    public struct Move // provide infinity and omega as a position
    {
        public Vector3Int pos;
        public Vector2Int dir;

        public enum Space : byte 
        {
            NORMAL,
            OMEGA,
            INFINITY
        } public Space space;

        public static Move zero { get => new Move((0, 0, 0).v(), (0, 0).v()); }

        public Move next {get => new Move((pos.V2() + dir).V3(), dir, space);}
        public Move prev {get => new Move((pos.V2() - dir).V3(), dir, space);}
        public Move flat {get => new Move(pos.V2().V3(), dir,  space);}

        public Move(Vector3Int pos, Vector2Int dir, Space space = Space.NORMAL) =>
            (this.pos, this.dir, this.space) = (pos, dir, space);

        public override string ToString() =>
            $"{pos.x} {pos.y} {pos.z} => {dir.x} {dir.y}{(space != Space.NORMAL? $" ({space})" : "")}";

        public static int Angle(Move a, Move b) =>
            Mathf.RoundToInt(Vector2.Angle(a.dir, b.dir) / 90) * 90;
        public static int Angle(Movement m) =>
            Angle(m.start, m.end);

        public static Move operator -(Move m) => 
            new Move(m.pos, -m.dir);

        public static Move operator +(Move l, Move r) => 
            new Move(l.pos + r.pos, l.dir + r.dir);

        public static Move operator *(Move m, int i) => 
            new Move(m.pos, m.dir * i);

        public static Movement operator & (Move l, Move r) => 
            new Movement(l, r);

        public static bool operator ==(Move a, Move b) => 
            a.pos == b.pos && a.dir == b.dir && a.space == b.space;

        public static bool operator !=(Move a, Move b) => 
            a.pos != b.pos || a.dir != b.dir || a.space != b.space;

         public override bool Equals(object obj) =>
            obj is Move && (Move)obj == this;

        public override int GetHashCode() =>
            base.GetHashCode();
    }

    public struct Movement 
    {
        public Move start, end;

        public static Movement zero { get => new Movement(Move.zero, Move.zero); }

        public Movement next { get => new Movement(end.next, end.next); }
        public Movement prev { get => new Movement(start.prev, start.prev); }
        public Movement flat { get => new Movement(start.flat, end.flat); }
        public int rotation { get => Mathf.RoundToInt(Vector2.Angle(start.dir, end.dir)); }

        public Movement(Move start, Move end) =>
            (this.start, this.end) = (start, end);

        public override string ToString() =>
            start != end? $"{start}; {end}": start.ToString();

        public static Movement Simple(Move m) => 
            new Movement(m, m);
        public static Movement Simple(Vector3Int pos, Vector2Int dir) =>
            Simple(new Move(pos, dir));

        public static Movement operator -(Movement m) =>
            new Movement(m.start, -m.end);

        public static bool operator ==(Movement a, Movement b) => 
            a.start == b.start && a.end == b.end;
        
        public static bool operator !=(Movement a, Movement b) => 
            a.start != b.start || a.end != b.end;

        public override bool Equals(object obj) =>
            obj is Movement && (Movement)obj == this;

        public override int GetHashCode() =>
            base.GetHashCode();
    }
}