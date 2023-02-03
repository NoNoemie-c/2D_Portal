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
        public readonly int ID;
        public static int LastID;
    
        public Tile(in ReadOnlySpan<char> s) 
        {
            if (s.Length == 0) 
                throw new ArgumentNullException("s was null lol wat");

            isPlayer = s[0].b();
            
            ReadOnlySpan<char> facesTxt;
            if (s[1] == '(')
            {
                int curlyIndex = s.IndexOf(')');
                ID = int.Parse(s[2..curlyIndex]);
                facesTxt = s[(curlyIndex + 2)..^1];
            }
            else
            {
                int curlyIndex = s.IndexOf('{');
                ID = int.Parse(s[1..curlyIndex]);
                facesTxt = s[(curlyIndex + 1)..^1];
            }
            
            faces = new TileFaces(facesTxt);
        }
        public Tile(bool isPlayer, in TileFaces faces, int ID = -1) 
        {
            this.ID = ID < 0? LastID ++ : ID;

            this.isPlayer = isPlayer;
            this.faces = faces;
        }
        public Tile(in Face f, bool isPlayer = false, int ID = -1) 
        {
            this.ID = ID < 0? LastID ++ : ID;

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

        public Tile ChangeId(int id) => 
            new Tile(isPlayer, faces, id);

        public void Compile(StringBuilder sb)  
        {
            sb.Append(isPlayer? "1" : "0");
            sb.Append(ID);
            sb.Append("{");
            faces.Compile(sb);
            sb.Append("}");
        }

        public static bool operator ==(in Tile left, in Tile right) =>
            left.ID == right.ID;

        public static bool operator !=(in Tile left, in Tile right) =>
            left.ID != right.ID;

        public static bool PropertiesEqual(in Tile a, in Tile b) =>
            a.isPlayer == b.isPlayer && a.faces == b.faces;

        public override int GetHashCode() =>
            ID;
    }
}
