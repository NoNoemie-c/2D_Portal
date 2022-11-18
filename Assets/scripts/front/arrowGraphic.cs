using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using System.Linq;

[ExecuteAlways] [RequireComponent(typeof(CanvasRenderer))]
public sealed class arrowGraphic : MaskableGraphic
{
    public int HalfVerticesAmount;

    [SerializeField] private List<Vector2> _points = new List<Vector2>();
    public List<Vector2> controlPoints
    {
        get => _points;
        set 
        {
            _points = value;
            SetVerticesDirty();
        }
    }

    public float thickness, headMultiplier = 2, headHeight = 2;
    public bool useWorldSpace, optimize;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        foreach (Vector2 v in _points)
            Gizmos.DrawSphere(useWorldSpace? v : transform.TransformPoint(v), 10);
    }

    protected override void OnPopulateMesh(VertexHelper vh) 
    {
        if (controlPoints.Count < 2)
            return;

        vh.Clear();

        UIVertex vert = UIVertex.simpleVert;
        vert.color = color;

        int[] HalfVerticesAmountArray = Enumerable.Range(0, HalfVerticesAmount).ToArray();

        Vector2[] ControlPoints = (useWorldSpace?
                controlPoints.Select(x => transform.InverseTransformPoint(x).V2()) :
                controlPoints.Where(x => true)
            ).Reverse().ToArray();

        Vector2[] points = HalfVerticesAmountArray.Select(i => ControlPoints.bezier(i / (float) HalfVerticesAmount)).ToArray();

        if (optimize)
        {
            float[] angles = HalfVerticesAmountArray.Skip(1).Select(x => Vector2.Angle(points[x], points[x - 1])).ToArray();
            float verticesPerAngle = angles.Sum() / HalfVerticesAmount; 

            points = angles
                .Select(x => x * verticesPerAngle)
                .SelectMany((x, i) => 
                    Enumerable.Range(0, Mathf.CeilToInt(x))
                    .Select(j => (i + j) / ((float) HalfVerticesAmount))
                ).Select(ControlPoints.bezier).ToArray();
                
            points.Foreach(x => print(x));
        }

        Vector2 pointA = (0, 0).v(), pointB, pointC, tan = (0, 0).v(), norm = (0, 0).v();
        for (int i = 0; i < points.Length; i++) 
        {
            pointA = points[i];
            pointB = points[Mathf.Min(points.Length - 1, i + 1)];
            pointC = points[Mathf.Max(0, i - 1)];
            tan = (pointB - pointC).normalized;
            norm = tan.Rotate(90);

            vert.position = pointA + norm * thickness;
            vh.AddVert(vert);

            vert.position = pointA + -norm * thickness;
            vh.AddVert(vert);
        }

        for (int i = 0; i < points.Length * 2 - 2; i += 2) 
        {
            vh.AddTriangle(i + 0, i + 1, i + 2);
            vh.AddTriangle(i + 3, i + 2, i + 1);
        }

        // head
        vert.position = pointA + norm * headMultiplier * thickness;
        vh.AddVert(vert);
        vert.position = pointA + -norm * headMultiplier * thickness;
        vh.AddVert(vert);
        vert.position = pointA + headHeight * tan * headMultiplier * thickness;
        vh.AddVert(vert);

        vh.AddTriangle(vh.currentVertCount - 1, vh.currentVertCount - 2, vh.currentVertCount - 3);
    }
}