using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace portalBan
{
    public struct TileFaces
    {
        public Face Up, Right, Down, Left;

        /* public IEnumerable<(Vector2Int, Face)> EnumerateCoords() {
            var e = new CoordsFaceEnumerator(Up, Right, Down, Left);

            while (e.MoveNext())
                yield return e.Current;
        } */

        public TileFaces(in Face f) =>
            Up = Right = Down = Left = f;
        public TileFaces(in ReadOnlySpan<char> s)
        {
            Span<Range> faces = stackalloc Range[4];
            s.Split(ref faces, ',');

            if (faces[1].Equals(default))
                Up = Right = Down = Left = new Face(s);
            else
            {
                Up = new Face(s[faces[0]]);
                Right = new Face(s[faces[1]]);
                Down = new Face(s[faces[2]]);
                Left = new Face(s[faces[3]]);
            }
        }
        public TileFaces(in Face up, in Face right, in Face down, in Face left) =>
            (Up, Right, Down, Left) = (up, right, down, left);

        public Face this[int index] =>
            index switch 
            {
                0 => Up,
                1 => Right,
                2 => Down,
                3 => Left,
                _ => throw new IndexOutOfRangeException(nameof(index))
            };
        public Face this[Vector2Int index] =>
            index switch 
            {
                (0, 1) => Up,
                (1, 0) => Right,
                (0, -1) => Down,
                (-1, 0) => Left,
                _ => throw new ArgumentOutOfRangeException(nameof(index), index.ToString())
            };

        public FaceEnumerator GetEnumerator()
        {
            return new FaceEnumerator(Up, Right, Down, Left);
        }

        public bool All(Func<Face, bool> predicate)
        {
            foreach (Face face in this)
                if (!predicate(face))
                    return false;
            
            return true;
        }
        public bool Any(Func<Face, bool> predicate)
        {
            foreach (Face face in this)
                if (predicate(face))
                    return true;
            
            return false;
        }

        public bool AreEqual() =>
            Up == Right && Up == Down && Up == Left;

        public void Compile(StringBuilder sb)
        {
            if (AreEqual())
                Up.Compile(sb);
            else
            {
                Up.Compile(sb);
                sb.Append(",");
                Right.Compile(sb);
                sb.Append(",");
                Down.Compile(sb);
                sb.Append(",");
                Left.Compile(sb);
            }

        }
        public static bool operator ==(in TileFaces a, in TileFaces b) =>
            a.Up == b.Up && a.Right == b.Right && a.Down == b.Down && a.Left == b.Left;
        public static bool operator !=(in TileFaces a, in TileFaces b) =>
            a.Up != b.Up || a.Right != b.Right || a.Down != b.Down || a.Left != b.Left;
    }

    public ref struct FaceEnumerator
    {
        private Face Up, Right, Down, Left;
        private int i;

        public FaceEnumerator(in Face up, in Face right, in Face down, in Face left) =>
            (Up, Right, Down, Left, i) = (up, right, down, left, -1);
        
        public Face Current => 
            i switch 
            {
                0 => Up,
                1 => Right,
                2 => Down,
                _ => Left
            };

        public bool MoveNext()
        {
            i ++;
            return i != 4;
        }
    }

    public ref struct CoordsFaceEnumerator
    {
        private Face Up, Right, Down, Left;
        private int i;

        public CoordsFaceEnumerator(in Face up, in Face right, in Face down, in Face left) =>
            (Up, Right, Down, Left, i) = (up, right, down, left, -1);
        
        public (Vector2Int, Face) Current => 
            i switch 
            {
                0 => ((0, 1).v(), Up),
                1 => ((1, 0).v(), Right),
                2 => ((0, -1).v(), Down),
                _ => ((-1, 0).v(), Left)
            };

        public bool MoveNext()
        {
            i ++;
            return i != 4;
        }
    }
}
