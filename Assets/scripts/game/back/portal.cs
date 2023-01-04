using System.Text;
using System.Collections.Generic;
using sfx;
using UnityEngine;
using System;

namespace portalBan
{
    public readonly struct Portal
    {
        public readonly int type, omegaLevel, infinityLevel;

        private static Portal? _new;
        public static Portal New => 
            _new ?? (_new = new Portal(0)).Value;

        public Portal(int type, int omegaLevel = 0, int infinityLevel = 0) =>
            (this.type, this.omegaLevel, this.infinityLevel) = (type, infinityLevel, omegaLevel);
        public Portal(in ReadOnlySpan<char> s) 
        {
            omegaLevel = infinityLevel = 0;

            int iIndex = s.IndexOf('i') + 1, oIndex = s.IndexOf('o') + 1;

            if (iIndex == 0 && oIndex == 0)
                type = int.Parse(s);
            else if (oIndex == 0)
            {
                type = int.Parse(s[..(iIndex - 1)]);
                infinityLevel = int.Parse(s[iIndex..]);
            }
            else if (iIndex == 0)
            {
                type = int.Parse(s[..(oIndex - 1)]);
                omegaLevel = int.Parse(s[oIndex..]);
            }
            else
            {
                type = int.Parse(s[..(iIndex - 1)]);
                infinityLevel = int.Parse(s[iIndex..(oIndex - 1)]);
                omegaLevel = int.Parse(s[oIndex..]);
            }
        }

        public bool IsPortal() =>
            type != 0;

        public bool IsNull() =>
            type == 0;

        public bool canBeSimpleEntered() =>
            type != 0 && Main.portals[type].simpleEnter != 0;

        public bool canBeHardEntered() =>
            type != 0 && Main.portals[type].hardEnter != 0;

        public bool canBeRemoteEntered() =>
            type != 0 && Main.portals[type].remoteEnter != 0;

        public static bool operator ==(in Portal a, in Portal b) => 
            a.type == b.type && a.omegaLevel == b.omegaLevel && a.infinityLevel == b.infinityLevel;

        public static bool operator !=(in Portal a, in Portal b) => 
            a.type != b.type || a.omegaLevel != b.omegaLevel || a.infinityLevel != b.infinityLevel;

        public void Compile(StringBuilder sb)  {
            sb.Append(type);
            
            if (infinityLevel > 0)
            {
                sb.Append("i");
                sb.Append(infinityLevel);
            }

            if (omegaLevel > 0) 
            {
                sb.Append("o");
                sb.Append(omegaLevel);
            }
        }
    }
}