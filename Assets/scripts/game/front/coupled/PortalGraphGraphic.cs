using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using portalBan;
using UnityEngine.UI;
using System;

public class PortalGraphRenderer : MonoBehaviour
{
    [SerializeField] private float arrowThickness, arrowDist;
    private static GameObject PortalGraphNodePrefab, PortalGraphEdgePrefab;
    public static PortalGraphRenderer Instance;

    void Start()
    {
        Instance = this;
    }

    public void Draw(Dictionary<int, PortalType> dict)
    {
        var graph = GraphGenerator.Gen(dict, arrowThickness, arrowDist);
        Transform transform = this.transform;

        foreach (var node in graph.points)
        {
            var i = Instantiate(PortalGraphNodePrefab, node.Value, Quaternion.identity, transform).GetComponent<Image>();
            i.color = dict[node.Key].color;
        }

        foreach (var edge in graph.edges)
        {
            var a = Instantiate(PortalGraphEdgePrefab, (0, 0, 0).v(), Quaternion.identity, transform).GetComponent<LinearArrowGraphic>();
            (a.controlPointA, a.controlPointB) = edge.Item1;
            a.drawType = edge.Item2 switch 
            {
                GraphGenerator.ArrowType.Hard => LinearArrowGraphic.DrawType.Double,
                GraphGenerator.ArrowType.Simple => LinearArrowGraphic.DrawType.Normal,
                GraphGenerator.ArrowType.Remote => LinearArrowGraphic.DrawType.Dotted,
                _ => throw new Exception("litteraly impossible exception")
            };
        }
    }
}
