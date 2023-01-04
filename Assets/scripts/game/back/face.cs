using System;
using System.Text;
using UnityEngine;

namespace portalBan
{
    public readonly struct Face 
    {
        // make player a face property ? 

        public readonly bool IsPushable, IsPullable, IsPortalable, IsEnterable;
        public readonly Portal CurrentPortal;

        private static Face? _new;
        public static Face New => 
            _new ?? (_new = new Face(false, false, false, false, Portal.New)).Value;

        public Face(in ReadOnlySpan<char> s) 
        {
            if (s.Length == 1)
            {
                if (s[0] == '0')
                {
                    IsPushable = IsPullable = IsEnterable = false;
                    IsPortalable = false;
                    CurrentPortal = Portal.New;
                    return;
                } 
                IsPushable = IsPullable = IsEnterable = false;
                IsPortalable = true;
                CurrentPortal = Portal.New;
                return;
            }
            IsPushable = s[0].b();
            IsPullable = s[1].b();
            IsPortalable = s[2].b();
            IsEnterable = s[3].b();
            
            CurrentPortal = new Portal(s[5..^1]);
        }
        public Face(bool IsPushable, bool IsPullable, bool IsPortalable, bool IsEnterable, in Portal CurrentPortal) =>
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

        public static bool operator ==(in Face a, in Face b) =>
            a.IsEnterable == b.IsEnterable && a.IsPullable == b.IsPullable && a.IsPortalable == b.IsPortalable && a.IsPushable == b.IsPushable && a.CurrentPortal == b.CurrentPortal;

        public static bool operator !=(in Face a, in Face b) =>
            a.IsEnterable != b.IsEnterable || a.IsPullable != b.IsPullable || a.IsPortalable != b.IsPortalable || a.IsPushable != b.IsPushable || a.CurrentPortal != b.CurrentPortal;
    }
}
