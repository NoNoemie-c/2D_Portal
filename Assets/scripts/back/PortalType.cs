using System;
using System.Text;
using UnityEngine;

namespace portalBan
{
    public sealed class PortalType 
    {
        public int simpleEnter, hardEnter, remoteEnter;
        public Color color;
        public int id;

        public PortalType(int id, Color color, int simpleEnter = 0, int hardEnter = 0, int remoteEnter = 0)  
        {
            this.simpleEnter = simpleEnter;
            this.hardEnter = hardEnter;
            this.remoteEnter = remoteEnter;
            this.color = color;
            this.id = id;
        }

        public PortalType(string s) 
        {
            string[] array = s.Replace(")", "").Split('(', StringSplitOptions.RemoveEmptyEntries);

            id = int.Parse(array[0]);
            color = array[1].ToColor();
            simpleEnter = int.Parse(array[2]);
            hardEnter = int.Parse(array[3]);
            remoteEnter = int.Parse(array[4]);
        }

        public Portal Enter() =>
            new Portal(simpleEnter);

        public Portal HardEnter() =>
            new Portal(hardEnter);

        public Portal RemoteEnter() =>
            new Portal(remoteEnter);

        public override string ToString() 
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("(");
            sb.Append(id);
            sb.Append(")(");
            sb.Append(color.ToBase(16));
            sb.Append(")(");
            sb.Append(simpleEnter);
            sb.Append(")(");
            sb.Append(hardEnter);
            sb.Append(")(");
            sb.Append(remoteEnter);
            sb.Append(")");

            return sb.ToString();
        }
    }
}