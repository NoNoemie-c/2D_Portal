using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace portalBan 
{
    public static class GraphGenerator 
    {
        public enum ArrowType : int 
        {
            None,
            Simple,
            Hard,
            Remote
        }

        public struct Graph {
            public Dictionary<int, Vector2> points;
            public ((Vector2, Vector2), ArrowType)[] edges;

            public Graph(Dictionary<int, Vector2> points, ((Vector2, Vector2), ArrowType)[] edges)
            {
                this.points = points;
                this.edges = edges;
            }
        }

        public static Graph Gen(Dictionary<int, PortalType> p, float radius, float arrowDist, float arrowNodeDist)
        {
            float idToInter(int x) =>
                ((float) x) / p.Count * 2 * Mathf.PI;
            Vector2 unitCircle(float theta) =>
                (Mathf.Cos(theta), Mathf.Sin(theta)).v();

            Dictionary<int, Vector2> portalPoses = p.Keys // gen that by turning it into a tree ? (root is arbitrary) possibly regular polygon
                .Select(x => (x, unitCircle(idToInter(x)) * radius))
                .ToDictionary(x => x.Item1, x => x.Item2);

            return new Graph(portalPoses, GenArrows(p, portalPoses, arrowDist, arrowNodeDist));
        }

        public static ((Vector2 A, Vector2 B), ArrowType)[] GenArrows(Dictionary<int, PortalType> p, Dictionary<int, Vector2> portalPoses, float arrowDist, float arrowNodeDist) 
        {
            Dictionary<int, (int end, ArrowType type)> links = 
                p.Where(x => x.Value.simpleEnter != 0).Select(x => (x.Key, (x.Value.simpleEnter, ArrowType.Simple))).Concat(
                p.Where(x => x.Value.hardEnter != 0).Select(x => (x.Key, (x.Value.hardEnter, ArrowType.Hard)))).Concat(
                p.Where(x => x.Value.remoteEnter != 0).Select(x => (x.Key, (x.Value.remoteEnter, ArrowType.Remote))))
                .ToDictionary(x => x.Item1, x => x.Item2);

            ((Vector2 A, Vector2 B) v, ArrowType type)[] output = links
                .Select(x => ((portalPoses[x.Key], portalPoses[x.Value.Item1]), x.Value.Item2))
                .ToArray();

            (Vector2, Vector2) Min((Vector2, Vector2) v) =>
                v.Item1.magnitude <= v.Item2.magnitude? v : (v.Item2, v.Item1);
                
            IEnumerable<IGrouping<(Vector2 A, Vector2 B), ((Vector2 A, Vector2 B) v, ArrowType type)>> arrowGroups = output
                .GroupBy(x => Min(x.Item1));
            Dictionary<(Vector2 A, Vector2 B), int> arrowGroupsCount = arrowGroups
                .ToDictionary(x => x.Key, x => x.Count());

            // put the bezier's other ctrl pts (maybe not, use straights instead (good luck rewriting arrow.cs btw)) 

            return output.Select(x => {
                int count = arrowGroupsCount[Min(x.Item1)];

                Vector2 v = x.v.A.Rotate(90) * arrowDist * ((arrowGroups.First(y => y.Key == Min(x.Item1))
                    .FindIndex(y => y == x) - count / 2f) / count);

                return ((x.v.A + v + (x.v.B - x.v.A).normalized * arrowNodeDist, 
                         x.v.B + v + (x.v.A - x.v.B).normalized * arrowNodeDist), x.type);
            }).ToArray();
        }
    }
}