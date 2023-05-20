using System;
using System.Linq;
using System.Text;
using UnityEngine;

namespace portalBan
{
    public sealed class PortalType 
    {
        public int simpleEnter, hardEnter, remoteEnter;
        public Color color;
        public int id;

        public PortalType(int id, in Color color, int simpleEnter = 0, int hardEnter = 0, int remoteEnter = 0) =>
            (this.id, this.color, this.simpleEnter, this.hardEnter, this.remoteEnter) = (id, color, simpleEnter, hardEnter, remoteEnter);
        public PortalType(in ReadOnlySpan<char> s) 
        {
            if (s[0] == '(')
            {
                Span<Range> array = stackalloc Range[5];
                s.Split(ref array, '(', StringSplitOptions.RemoveEmptyEntries);

                id = int.Parse(s[array[0]][..^1]);
                color = s[array[1]][..^1].ToString().ToColor();
                simpleEnter = int.Parse(s[array[2]][..^1]);
                hardEnter = int.Parse(s[array[3]][..^1]);
                remoteEnter = int.Parse(s[array[4]][..^1]);
            }
            else
            {
                Span<Range> array = stackalloc Range[5];
                s.Split(ref array, ',', StringSplitOptions.RemoveEmptyEntries);

                id = int.Parse(s[array[0]]);
                color = s[array[1]].ToString().ToColor();
                simpleEnter = int.Parse(s[array[2]]);
                hardEnter = int.Parse(s[array[3]]);
                remoteEnter = int.Parse(s[array[4]]);
            }
        }

        public Portal Enter() =>
            new Portal(simpleEnter);

        public Portal HardEnter() =>
            new Portal(hardEnter);

        public Portal RemoteEnter() =>
            new Portal(remoteEnter);

        public void Compile(StringBuilder sb)  
        {
            sb.Append(id);
            sb.Append(',');
            sb.Append(color.ToBase(16));
            sb.Append(',');
            sb.Append(simpleEnter);
            sb.Append(',');
            sb.Append(hardEnter);
            sb.Append(',');
            sb.Append(remoteEnter);
        }
    }
}