
using System;

namespace portalBan
{
    public static class portalBanExtensions
    {
        public static TileStack[,] clone(this TileStack[,] list) 
        {
            if (list is null)
                throw new ArgumentNullException("list", "tried to clone a null grid");

            int w = list.GetLength(0), h = list.GetLength(1);

            var clone = new TileStack[w, h];

            foreach (int i in ..w)
                foreach (int j in ..h)
                    clone[i, j] = new(list[i, j]);

            return clone;
        }
    }
}