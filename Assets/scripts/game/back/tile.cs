using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;

namespace portalBan 
{
    public readonly struct Tile
    {
        public readonly TileFaces faces;
        public readonly bool isPlayer;
        public readonly bool isReward; 
    
        public Tile(in ReadOnlySpan<char> s) 
        {
            if (s.Length == 0) 
                throw new ArgumentNullException("s was null lol wat");

            isPlayer = s[0].b();
            isReward = s[1].b();
            faces = new TileFaces(s[3..^1]);
        }
        public Tile(bool isPlayer, in TileFaces faces, bool isReward = false) 
        {
            this.isReward = isReward;
            this.isPlayer = isPlayer;
            this.faces = faces;
        }
        public Tile(in Face f, bool isPlayer = false, bool isReward = false) 
        {
            this.isReward = isReward;
            this.isPlayer = isPlayer;
            faces = new TileFaces(f);
        }

        public bool hasPortal(in Portal p) 
        {
            foreach (Face f in faces)
                if (f.CurrentPortal == p)
                    return true;

            return false;
        }

        public List<Vector2Int> getDirOf(in Portal p) 
        {
            List<Vector2Int> dir = new List<Vector2Int>();

            foreach (Vector2Int v in Coords.Dirs)
                if (faces[v].CurrentPortal == p)
                    dir.Add(v);

            return dir;
        } 

        public Tile rotate(int theta) 
        {
            theta %= 4;
            if (theta == 0) 
                return this;

            return theta switch 
            {
                3 => new Tile(isPlayer, new TileFaces(faces.Right, faces.Down, faces.Left, faces.Up)),
                1 => new Tile(isPlayer, new TileFaces(faces.Left, faces.Up, faces.Right, faces.Down)),
                _ => new Tile(isPlayer, new TileFaces(faces.Down, faces.Left, faces.Up, faces.Right))
            };
        }

        public void Compile(StringBuilder sb)  
        {
            sb.Append(isPlayer? "1" : "0");
            sb.Append(isReward? "1" : "0");
            sb.Append("{");
            faces.Compile(sb);
            sb.Append("}");
        }

        public static bool operator ==(in Tile left, in Tile right) =>
            ReferenceEquals(left, right);

        public static bool operator !=(in Tile left, in Tile right) =>
            !ReferenceEquals(left, right);

        public static bool PropertiesEqual(in Tile a, in Tile b) =>
            a.isPlayer == b.isPlayer && a.faces == b.faces;
    }
}
