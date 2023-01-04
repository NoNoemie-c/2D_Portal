using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using portalBan;
using UnityEngine.UI;
using System;

public class PortalGraphGraphic : MonoBehaviour
{
    [SerializeField] private float arrowThickness, arrowDist, radius, arrowNodeDist;
    private static GameObject PortalGraphNodePrefab, PortalGraphEdgePrefab;
    public static PortalGraphGraphic Instance;

    void Awake()
    {
        Instance = this;
        
        PortalGraphNodePrefab = Resources.Load<GameObject>("prefabs/PortalGraphNodePrefab");
        PortalGraphEdgePrefab = Resources.Load<GameObject>("prefabs/PortalGraphEdgePrefab");
    }

    public void Draw(Dictionary<int, PortalType> dict)
    {
        var graph = GraphGenerator.Gen(dict, radius, arrowDist, arrowNodeDist);
        Transform transform = this.transform;

        foreach (var node in graph.points)
        {
            var i = Instantiate(PortalGraphNodePrefab, (0, 0, 0).v(), Quaternion.identity, transform).GetComponent<Image>();
            i.transform.localPosition = node.Value;
            i.color = dict[node.Key].color;

            i.enabled = true;
        }

        foreach (var edge in graph.edges)
        {
            var a = Instantiate(PortalGraphEdgePrefab, (0, 0, 0).v(), Quaternion.identity, transform).GetComponent<LinearArrowGraphic>();
            a.transform.localPosition = (0, 0, 0).v();
            var (A, B) = edge.Item1;
            a.controlPointA = A;
            a.controlPointB = B + (A - B).normalized * arrowThickness * a.headMultiplier * 2;
            a.drawType = arrowType2DrawType(edge.Item2); 
            a.thickness = arrowThickness;
            
            a.enabled = true;
        }
    }

    private static LinearArrowGraphic.DrawType arrowType2DrawType(in GraphGenerator.ArrowType a) =>
        a switch 
        {
            GraphGenerator.ArrowType.Hard => LinearArrowGraphic.DrawType.Double,
            GraphGenerator.ArrowType.Simple => LinearArrowGraphic.DrawType.Normal,
            GraphGenerator.ArrowType.Remote => LinearArrowGraphic.DrawType.Dotted,
            _ => throw new Exception("litteraly impossible exception")
        };
}
