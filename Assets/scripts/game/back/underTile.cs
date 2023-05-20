using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;

namespace portalBan 
{
    public readonly struct UnderTile
    {
        public readonly bool IsGoal, IsPlayerGoal;
        public readonly Portal StartingPortal;
        public readonly int lvlId;

        private static UnderTile? _new;
        public static UnderTile New => 
            _new ?? (_new = new UnderTile(Portal.New)).Value;
    
        public UnderTile(in ReadOnlySpan<char> s) 
        {
            if (s.Length == 0)
                throw new ArgumentNullException("s was null or empty string");

            if (s.Length == 1)
                this = New;
            else 
            {
                IsGoal = s[0].b();
                IsPlayerGoal = s[1].b();

                if (s[2] == '(')
                {
                    var other = s[3..];
                    Span<Range> S = stackalloc Range[2];
                    other.Split(ref S, '(', StringSplitOptions.RemoveEmptyEntries);

                    StartingPortal = new Portal(other[S[0]][..^1]);
                    lvlId = S[1].Equals(default(Range))? int.Parse(other[S[1]][..^1]) : -1;
                }
                else
                {
                    var other = s[2..];
                    Span<Range> S = stackalloc Range[2];
                    other.Split(ref S, '(', StringSplitOptions.RemoveEmptyEntries);

                    StartingPortal = new Portal(other[S[0]]);
                    lvlId = S[1].Equals(default(Range))? int.Parse(other[S[1]][..^1]) : -1;
                }
                
            }
        }
        public UnderTile(in Portal StartingPortal, bool IsGoal = false, bool IsPlayerGoal = false, int lvlId = -1) =>
            (this.IsGoal, this.StartingPortal, this.IsPlayerGoal, this.lvlId) = (IsGoal, StartingPortal, IsPlayerGoal, lvlId);

        public bool hasPortal(in Portal p) =>
            StartingPortal == p;

        public Vector2Int getDirOf(in Portal p) =>
            StartingPortal == p? 
                (0, 0).v() :
                throw new InvalidOperationException($"tried to get dir of {p} but didn't check hasPortal()");

        public bool IsSatisfied(in Tile[] t) =>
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

            StartingPortal.Compile(sb);

            if (lvlId != 0)
            {
                sb.Append("(");
                sb.Append(lvlId);
                sb.Append(")");
            }
        }

        public static bool operator ==(in UnderTile a, in UnderTile b) => 
            a.IsGoal == b.IsGoal && a.IsPlayerGoal == b.IsPlayerGoal && a.lvlId == b.lvlId && a.StartingPortal == b.StartingPortal;

        public static bool operator !=(in UnderTile a, in UnderTile b) =>
            a.IsGoal != b.IsGoal || a.IsPlayerGoal != b.IsPlayerGoal || a.lvlId != b.lvlId || a.StartingPortal != b.StartingPortal;
    }
}
