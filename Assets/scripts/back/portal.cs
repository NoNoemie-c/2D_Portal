using System.Text;
using System.Collections.Generic;
using sfx;

namespace portalBan
{
    public struct Portal
    {
        public int type;
        public int omegaLevel, infinityLevel;

        public Portal(int type, int omegaLevel = 0, int infinityLevel = 0) 
        {
            this.type = type;
            this.omegaLevel = omegaLevel;
            this.infinityLevel = infinityLevel;
        }
        public Portal(string s) 
        {
            omegaLevel = infinityLevel = 0;

            string[] splitI = s.Split('i'), splitO;
            if (splitI.Length == 2) 
            {
                splitO = splitI[1].Split('o');
                if (splitO.Length == 2) 
                {
                    infinityLevel = int.Parse(splitO[0]);
                    omegaLevel = int.Parse(splitO[1]);
                } 
                else
                    infinityLevel = int.Parse(splitI[1]);

                type = int.Parse(splitI[0]);
            } 
            else 
            {
                splitO = splitI[0].Split('o');
                if (splitO.Length == 2) 
                {
                    omegaLevel = int.Parse(splitO[1]);
                    type = int.Parse(splitO[0]);
                } 
                else
                    type = int.Parse(s);
            }
        }

        public bool canBeSimpleEntered() =>
            type != 0 && Main.portals[type].simpleEnter != 0;

        public bool canBeHardEntered() =>
            type != 0 && Main.portals[type].hardEnter != 0;

        public bool canBeRemoteEntered() =>
            type != 0 && Main.portals[type].remoteEnter != 0;

        public static bool operator ==(Portal a, Portal b) => 
            a.type == b.type && a.omegaLevel == b.omegaLevel && a.infinityLevel == b.infinityLevel;

        public static bool operator !=(Portal a, Portal b) => 
            a.type != b.type || a.omegaLevel != b.omegaLevel || a.infinityLevel != b.infinityLevel;

        public override bool Equals(object obj) =>
            base.Equals(obj);

        public override int GetHashCode() =>
            base.GetHashCode();

        public override string ToString() {
            StringBuilder sb = new StringBuilder();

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

            return sb.ToString();
        }
    }
}