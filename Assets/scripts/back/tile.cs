using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;

namespace portalBan 
{
    public struct Tile
    {
        public Dictionary<Vector2Int, Face> faces;
        public bool isPlayer;
    
        public Tile(string s) 
        {
            if (s is null || s == "") 
                throw new ArgumentNullException("s was null lol wat");

            isPlayer = s[0].b();

            faces = new Dictionary<Vector2Int, Face>();
            string[] facesTxt = s.Substring(2, s.Length - 1 - 2).Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (facesTxt.Length == 1)
                for (int i = 0; i < 4; i++)
                    faces.Add(meta.Directions[i], new Face(facesTxt[0]));
            else
                for (int i = 0; i < 4; i++)
                    faces.Add(meta.Directions[i], new Face(facesTxt[i]));
        }
        public Tile(bool isPlayer, Dictionary<Vector2Int, Face> faces) 
        {
            this.isPlayer = isPlayer;
            if (faces == null) 
            {
                this.faces = new Dictionary<Vector2Int, Face>();

                for (int i = 0; i < 4; i++)
                    this.faces.Add(meta.Directions[i], Face.New);
            } 
            else
                this.faces = new Dictionary<Vector2Int, Face>(faces);
        }
        public Tile(Face f, bool isPlayer = false) 
        {
            this.isPlayer = isPlayer;

            faces = new Dictionary<Vector2Int, Face>();
            for (int i = 0; i < 4; i++)
                faces.Add(meta.Directions[i], f);
        }

        public bool hasPortal(Portal p) 
        {
            foreach (Face f in faces.Values)
                if (f.CurrentPortal == p)
                    return true;

            return false;
        }

        public List<Vector2Int> getDirOf(Portal p) 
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
                t.faces[Vector2Int.RoundToInt(meta.Directions[i].V2().Rotate(f))] = faces[meta.Directions[i]];

            return t;
        }

        public override string ToString() 
        {
            if (this == new Tile(false, null))
                return "";

            StringBuilder sb = new StringBuilder();

            sb.Append(isPlayer? 1 : 0);

            sb.Append("{");
            if (faces.Values.Distinct().Count() == 1)
                sb.Append(faces.Values.First());
            else 
            {
                foreach (Face f in faces.Values) 
                {
                    sb.Append(f);
                    sb.Append(",");
                }
                sb.Remove(sb.Length - 1, 1);
            }

            sb.Append("}");

            return sb.ToString();
        }

        public static bool operator ==(Tile left, Tile right) =>
            left.isPlayer == right.isPlayer && 
            ((left.faces == null && right.faces == null) || 
            (left.faces != null && right.faces != null && new Dictionary<Vector2Int, Face>(left.faces) == new Dictionary<Vector2Int, Face>(right.faces)));

        public static bool operator !=(Tile left, Tile right) =>
            !(left == right);

        public override bool Equals(object obj) =>
            base.Equals(obj);

        public override int GetHashCode() =>
            base.GetHashCode();  
    }
}
