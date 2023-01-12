

using System.Collections;
using System.Collections.Generic;

namespace portalBan
{
    public struct TileFaces
    {
        public Face Up, Right, Down, Left;

        public FaceEnumerator GetEnumerator()
        {
            return new FaceEnumerator(Up, Right, Down, Left);
        }
    }

    public ref struct FaceEnumerator
    {
        private Face Up, Right, Down, Left;
        private int i;

        public FaceEnumerator(Face up, Face right, Face down, Face left) =>
            (Up, Right, Down, Left, i) = (up, right, down, left, 0);
        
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
}
