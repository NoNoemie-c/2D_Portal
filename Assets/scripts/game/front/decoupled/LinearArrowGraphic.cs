using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using System.Linq;

[ExecuteAlways] [RequireComponent(typeof(CanvasRenderer))]
public sealed class LinearArrowGraphic : MaskableGraphic
{
    [SerializeField] private Vector2 _pointA;
    public Vector2 controlPointA
    {
        get => _pointA;
        set 
        {
            _pointA = value;
            SetVerticesDirty();
        }
    }

    [SerializeField] private Vector2 _pointB;
    public Vector2 controlPointB
    {
        get => _pointB;
        set 
        {
            _pointB = value;
            SetVerticesDirty();
        }
    }

    public enum DrawType 
    {
        Normal,
        Dotted,
        Double,
    }

    public DrawType drawType;
    public float thickness, headMultiplier = 2, headHeight = 2, dotLength = 2;
    public bool useWorldSpace;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(useWorldSpace? controlPointA : transform.TransformPoint(controlPointA), 10);
        Gizmos.DrawSphere(useWorldSpace? controlPointB : transform.TransformPoint(controlPointB), 10);
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        UIVertex vert = UIVertex.simpleVert;
        vert.color = color;
        
        Vector2 A = useWorldSpace? transform.TransformPoint(controlPointA) : controlPointA, 
            B = useWorldSpace? transform.TransformPoint(controlPointB) : controlPointB;
        Vector2 dir = (B - A).normalized, norm = dir.Rotate(90);

        switch (drawType)
        {
           case DrawType.Normal :
                PopulateBody(vh, vert, A, norm, thickness);
                PopulateBody(vh, vert, B, norm, thickness);

                TriangulateBody(vh, 0);
                break;
            case DrawType.Dotted :
                float t = 0;
                int count = 0;
                Vector2 delta = B - A;
                float max = delta.magnitude;
                while (t < 1)
                {
                    PopulateBody(vh, vert, A + delta * t, norm, thickness);
                    PopulateBody(vh, vert, A + delta * (t + dotLength / max), norm, thickness);
                    
                    TriangulateBody(vh, count);

                    count += 4;
                    t += 2 * dotLength / max;
                }
                break;
            case DrawType.Double :
                PopulateBody(vh, vert, A - norm * thickness, norm, thickness / 3);
                PopulateBody(vh, vert, B - norm * thickness, norm, thickness / 3);

                TriangulateBody(vh, 0);

                PopulateBody(vh, vert, A + norm * thickness, norm, thickness / 3);
                PopulateBody(vh, vert, B + norm * thickness, norm, thickness / 3);

                TriangulateBody(vh, 4);
                break;
            default :
                throw new Exception("litteraly impossible exception");
        }

        PopulateAndTriangulateHead(vh, vert, B, dir, norm);
    }

    private void PopulateBody(VertexHelper vh, UIVertex vert, Vector2 pos, Vector2 norm, float thickness)
    {
        vert.position = pos + norm * thickness;
        vh.AddVert(vert);

        vert.position = pos + -norm * thickness;
        vh.AddVert(vert);
    }

    private void TriangulateBody(VertexHelper vh, int i)
    {
        vh.AddTriangle(i + 0, i + 1, i + 2);
        vh.AddTriangle(i + 3, i + 2, i + 1);
    }

    private void PopulateAndTriangulateHead(VertexHelper vh, UIVertex vert, Vector2 pos, Vector2 dir, Vector2 norm)
    {
        vert.position = pos + norm * headMultiplier * thickness;
        vh.AddVert(vert);

        vert.position = pos - norm * headMultiplier * thickness;
        vh.AddVert(vert);

        vert.position = pos + headHeight * dir * headMultiplier * thickness;
        vh.AddVert(vert);

        vh.AddTriangle(vh.currentVertCount - 1, vh.currentVertCount - 2, vh.currentVertCount - 3);
    }
}