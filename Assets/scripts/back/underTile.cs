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

        public static UnderTile New => 
            new UnderTile(new Portal(0));
    
        public UnderTile(string s) 
        {
            IsGoal = s[0].b();
            IsPlayerGoal = s[1].b();

            string[] S = s.Replace(")", "").Split('(');

            StartingPortal = new Portal(S[1]);
            lvlId = S.Length > 2? int.Parse(S[2]) : -1;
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

        public override string ToString() 
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(IsGoal? 1 : 0);
            sb.Append(IsPlayerGoal? 1 : 0);

            sb.Append("(");
            sb.Append(StartingPortal);
            sb.Append(")");

            if (lvlId != 0)
            {
                sb.Append("(");
                sb.Append(lvlId);
                sb.Append(")");
            }

            return sb.ToString();
        }

        public static bool operator ==(UnderTile a, UnderTile b) => 
            a.IsGoal == b.IsGoal && a.IsPlayerGoal == b.IsPlayerGoal && a.lvlId == b.lvlId && a.StartingPortal == b.StartingPortal;

        public static bool operator !=(UnderTile a, UnderTile b) =>
            a.IsGoal != b.IsGoal || a.IsPlayerGoal != b.IsPlayerGoal || a.lvlId != b.lvlId || a.StartingPortal != b.StartingPortal;
    }
}
