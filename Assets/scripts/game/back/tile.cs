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
        public readonly Dictionary<Vector2Int, Face> faces;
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
            
            faces = new Dictionary<Vector2Int, Face>();
            var faceRanges = facesTxt.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (faceRanges.Length == 1)
            {
                Face f = new Face(facesTxt[faceRanges[0]]);
                for (int i = 0; i < 4; i++)
                    faces.Add(UnityExtensions.Directions[i], f);
            }
            else
                for (int i = 0; i < 4; i++)
                    faces.Add(UnityExtensions.Directions[i], new Face(facesTxt[faceRanges[i]]));
        }
        public Tile(bool isPlayer, Dictionary<Vector2Int, Face> faces, int ID = -1) 
        {
            this.ID = ID < 0? LastID ++ : ID;

            this.isPlayer = isPlayer;
            if (faces == null) 
            {
                this.faces = new Dictionary<Vector2Int, Face>();

                for (int i = 0; i < 4; i++)
                    this.faces.Add(UnityExtensions.Directions[i], Face.New);
            } 
            else
                this.faces = new Dictionary<Vector2Int, Face>(faces);
        }
        public Tile(in Face f, bool isPlayer = false, int ID = -1) 
        {
            this.ID = ID < 0? LastID ++ : ID;

            this.isPlayer = isPlayer;

            faces = new Dictionary<Vector2Int, Face>();
            for (int i = 0; i < 4; i++)
                faces.Add(UnityExtensions.Directions[i], f);
        }

        public bool hasPortal(in Portal p) 
        {
            foreach (Face f in faces.Values)
                if (f.CurrentPortal == p)
                    return true;

            return false;
        }

        public List<Vector2Int> getDirOf(in Portal p) 
        {
            List<Vector2Int> dir = new List<Vector2Int>();

            foreach (Vector2Int v in faces.Keys)
                if (faces[v].CurrentPortal == p)
                    dir.Add(v);

            return dir;
        } 

        public Tile rotate(float f) 
        {
            if (f == 0) 
                return this;

            f = Mathf.Round(f / 90) * 90;
            Tile t = new Tile(Face.New, isPlayer);

            for (int i = 0; i < faces.Count; i++)
                t.faces[Vector2Int.RoundToInt(UnityExtensions.Directions[i].V2().Rotate(f))] = faces[UnityExtensions.Directions[i]];

            return t;
        }

        public Tile ChangeId(int id) => 
            new Tile(isPlayer, faces, id);

        public void Compile(StringBuilder sb)  
        {
            sb.Append(isPlayer? "1" : "0");
            sb.Append(ID);
            sb.Append("{");
            if (faces.Values.Distinct().Count() == 1)
                faces.Values.First().Compile(sb);
            else 
            {
                foreach (Face f in faces.Values) 
                {
                    f.Compile(sb);
                    sb.Append(",");
                }
                sb.Remove(sb.Length-1, 1);
            }
            sb.Append("}");
        }

        public static bool operator ==(in Tile left, in Tile right) =>
            left.ID == right.ID;

        public static bool operator !=(in Tile left, in Tile right) =>
            left.ID != right.ID;

        public static bool PropertiesEqual(in Tile a, in Tile b) =>
            a.isPlayer == b.isPlayer && a.faces.SequenceEqual(b.faces);

        public override int GetHashCode() =>
            ID;
    }
}
