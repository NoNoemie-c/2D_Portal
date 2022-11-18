using System.Text;
using UnityEngine;

namespace portalBan
{
    public struct Face 
    {
        // make player a face property ? 

        public bool IsPushable, IsPullable, IsPortalable, IsEnterable;
        public Portal CurrentPortal;

        public static Face New {get => new Face("0010(0)"); }

        public Face(string s) 
        {
            IsPushable = s[0].b();
            IsPullable = s[1].b();
            IsPortalable = s[2].b();
            IsEnterable = s[3].b();
            
            CurrentPortal = new Portal(s.SubstringI(5, -1));
        }

        public override string ToString() 
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(IsPushable? 1 : 0);
            sb.Append(IsPullable? 1 : 0);
            sb.Append(IsPortalable? 1 : 0);
            sb.Append(IsEnterable? 1 : 0);
            sb.Append("(");
            sb.Append(CurrentPortal);
            sb.Append(")");

            return sb.ToString();
        }
    }
}
