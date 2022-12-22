using System.Text;
using UnityEngine;

namespace portalBan
{
    public struct Face 
    {
        // make player a face property ? 

        public bool IsPushable, IsPullable, IsPortalable, IsEnterable;
        public Portal CurrentPortal;

        private static Face? _new;
        public static Face New { 
            get => 
                _new ?? (_new = new Face {
                    IsPushable = false,
                    IsPullable = false,
                    IsEnterable = false,
                    IsPortalable = false,
                    CurrentPortal = new Portal(0)
                }).Value;
        }

        public Face(string s) 
        {
            switch (s)
            {
                case "0":
                    IsPushable = IsPullable = IsEnterable = false;
                    IsPortalable = false;
                    CurrentPortal = new Portal(0);
                    return;

                case "1":
                    IsPushable = IsPullable = IsEnterable = false;
                    IsPortalable = true;
                    CurrentPortal = new Portal(0);
                    return;

                default:
                    IsPushable = s[0].b();
                    IsPullable = s[1].b();
                    IsPortalable = s[2].b();
                    IsEnterable = s[3].b();
                    
                    CurrentPortal = new Portal(s[5..^1]);
                    return;
            }
        }
        public Face(bool IsPushable, bool IsPullable, bool IsPortalable, bool IsEnterable, Portal CurrentPortal) =>
            (this.IsPushable, this.IsPullable, this.IsPortalable, this.IsEnterable, this.CurrentPortal) = (IsPushable, IsPullable, IsPortalable, IsEnterable, CurrentPortal);

        public void Compile(StringBuilder sb)  
        {
            if (!IsPushable && !IsPullable && !IsEnterable && CurrentPortal.type == 0)
            {
                if (IsPortalable)
                    sb.Append(1);
                else
                    sb.Append(0);

                return;
            }

            sb.Append(IsPushable? "1" : "0");
            sb.Append(IsPullable? "1" : "0");
            sb.Append(IsPortalable? "1" : "0");
            sb.Append(IsEnterable? "1" : "0");
            sb.Append("(");
            CurrentPortal.Compile(sb);
            sb.Append(")");
        }

        public static bool operator ==(Face a, Face b) =>
            a.IsEnterable == b.IsEnterable && a.IsPullable == b.IsPullable && a.IsPortalable == b.IsPortalable && a.IsPushable == b.IsPushable && a.CurrentPortal == b.CurrentPortal;

        public static bool operator !=(Face a, Face b) =>
            a.IsEnterable != b.IsEnterable || a.IsPullable != b.IsPullable || a.IsPortalable != b.IsPortalable || a.IsPushable != b.IsPushable || a.CurrentPortal != b.CurrentPortal;
    }
}
