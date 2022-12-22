using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;

namespace portalBan 
{
    public struct UnderTile
    {
        public bool IsGoal, IsPlayerGoal;
        public Portal StartingPortal;
        public int lvlId;

        private static UnderTile? _new;
        public static UnderTile New => 
            _new ?? (_new = new UnderTile(new Portal(0))).Value;
    
        public UnderTile(string s) 
        {
            if (string.IsNullOrEmpty(s))
                throw new ArgumentNullException("s was null or empty string");

            if (s == "0")
                this = New;
            else 
            {
                IsGoal = s[0].b();
                IsPlayerGoal = s[1].b();

                string[] S = s.Replace(")", "").Split('(');

                StartingPortal = new Portal(S[1]);
                lvlId = S.Length > 2? int.Parse(S[2]) : -1;
            }
        }
        public UnderTile(Portal StartingPortal, bool IsGoal = false, bool IsPlayerGoal = false, int lvlId = -1) =>
            (this.IsGoal, this.StartingPortal, this.IsPlayerGoal, this.lvlId) = (IsGoal, StartingPortal, IsPlayerGoal, lvlId);

        public bool hasPortal(Portal p) =>
            StartingPortal == p;

        public Vector2Int getDirOf(Portal p) =>
            StartingPortal == p? 
                (0, 0).v() :
                throw new InvalidOperationException($"tried to get dir of {p} but didn't check hasPortal()");

        public bool IsSatisfied(Tile[] t) =>
            IsGoal?
                t.Any(p => !p.isPlayer) :
                IsPlayerGoal?
                    t.Any(p => p.isPlayer) :
                    true;

        public bool IsEmpty() =>
            !IsGoal && !IsPlayerGoal && lvlId < 1 && StartingPortal.type == 0;

        public void Compile(StringBuilder sb) 
        {
            if (IsEmpty())
            {
                sb.Append("0");
                return;
            }

            sb.Append(IsGoal? "1" : "0");
            sb.Append(IsPlayerGoal? "1" : "0");

            sb.Append("(");
            StartingPortal.Compile(sb);
            sb.Append(")");

            if (lvlId != 0)
            {
                sb.Append("(");
                sb.Append(lvlId);
                sb.Append(")");
            }
        }

        public static bool operator ==(UnderTile a, UnderTile b) => 
            a.IsGoal == b.IsGoal && a.IsPlayerGoal == b.IsPlayerGoal && a.lvlId == b.lvlId && a.StartingPortal == b.StartingPortal;

        public static bool operator !=(UnderTile a, UnderTile b) =>
            a.IsGoal != b.IsGoal || a.IsPlayerGoal != b.IsPlayerGoal || a.lvlId != b.lvlId || a.StartingPortal != b.StartingPortal;
    }
}
