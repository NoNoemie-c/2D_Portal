
using System.Collections.Generic;
using System.Linq;
using System;

namespace portalBan
{
    public unsafe readonly struct TileStack // finite array = 2000000000000000 % more efficient
    {
        public static const MaxTileStackHeight = 32;
        public readonly Tile* stack; // readonly dict

        public TileStack(Tile* stack) =>
            this.stack = stack is null? throw new ArgumentNullException("cant make a tileStack from a null dict") : stack;
        public TileStack(in TileStack t) =>
            this.stack = new (t.stack);

        public TileStack Clone() => 
            new TileStack(this.stack);

        public Dictionary<int, Face> AllFacesInDir(Movement m) =>
            stack.Select(x => new KeyValuePair<int, Face>(x.Key, x.Value.faces[-m.end.dir])).ToDictionary();

        public static implicit operator Dictionary<int, Tile>(in TileStack t) =>
            t.stack;

        public bool operator ==(TileStack a, TileStack b) =>
            a.hash == b.hash && a.Lower() 

        // dict lookup optis
    }
}
