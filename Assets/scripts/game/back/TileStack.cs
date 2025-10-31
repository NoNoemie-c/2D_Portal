
using System.Collections.Generic;
using System.Linq;
using System;

namespace portalBan
{
    public readonly struct TileStack // finite array = 2000000000000000 % more efficient
    {
        public readonly Dictionary<int, Tile> stack; // readonly dict

        public TileStack(Dictionary<int, Tile> stack) =>
            this.stack = stack is null? throw new ArgumentNullException("cant make a tileStack from a null dict") : new (stack);
        public TileStack(in TileStack t) =>
            this.stack = new (t.stack);

        public TileStack Clone() => 
            new TileStack(this.stack);

        public Dictionary<int, Face> AllFacesInDir(Movement m) =>
            stack.Select(x => new KeyValuePair<int, Face>(x.Key, x.Value.faces[-m.end.dir])).ToDictionary();

        public static implicit operator Dictionary<int, Tile>(in TileStack t) =>
            t.stack;

        // dict lookup optis
    }
}
