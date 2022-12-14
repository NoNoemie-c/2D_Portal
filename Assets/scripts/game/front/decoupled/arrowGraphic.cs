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

        Vector2[] ControlPoints = (useWorldSpace ?
                controlPoints.Select(x => transform.InverseTransformPoint(x).V2()) :
                (IEnumerable<Vector2>)controlPoints
            ).ToArray();

        if (controlPoints.Count == 2)
        {
            Vector2 A = ControlPoints[0], B = ControlPoints[1];
            Vector2 dir = (A - B).normalized, norm = dir.Rotate(90);
            PopulateBody(vh, vert, A, norm);
            PopulateBody(vh, vert, B, norm);

            TriangulateBody(vh, 2);

            PopulateAndTriangulateHead(vh, vert, B, dir);

            return;
        }

        Vector2[] points = ComputeCurve(ControlPoints);

        for (int i = 0; i < points.Length; i++)
            PopulateBody(vh, vert, points[i], points[Mathf.Min(points.Length - 1, i + 1)] - points[Mathf.Max(0, i - 1)]);

        TriangulateBody(vh, points.Length);

        // head
        PopulateAndTriangulateHead(vh, vert, points.Last(), points.Last() - points.SkipLast(1).Last());
    }

    private Vector2[] ComputeCurve(Vector2[] ControlPoints)
    {
        int[] HalfVerticesAmountArray = Enumerable.Range(0, HalfVerticesAmount).ToArray();

        Vector2[] points = HalfVerticesAmountArray.Select(i => ControlPoints.bezier(i / (float)HalfVerticesAmount)).ToArray();

        if (optimize)
        {
            float[] angles = HalfVerticesAmountArray.Skip(1).Select(x => Vector2.Angle(points[x], points[x - 1])).ToArray();
            float verticesPerAngle = angles.Sum() / HalfVerticesAmount;

            points = angles
                .Select(x => x * verticesPerAngle)
                .SelectMany((x, i) =>
                    Enumerable.Range(0, Mathf.CeilToInt(x))
                    .Select(j => (i + j) / ((float)HalfVerticesAmount))
                ).Select(ControlPoints.bezier).ToArray();

            points.Foreach(x => print(x));
        }

        return points;
    }

    private void PopulateBody(VertexHelper vh, UIVertex vert, Vector2 pos, Vector2 delta)
    {
        Vector2 tan = delta.normalized, norm = tan.Rotate(90);

        vert.position = pos + norm * thickness;
        vh.AddVert(vert);

        vert.position = pos + -norm * thickness;
        vh.AddVert(vert);
    }

    private void TriangulateBody(VertexHelper vh, int length)
    {
        for (int i = 0; i < length * 2 - 2; i += 2) 
        {
            vh.AddTriangle(i + 0, i + 1, i + 2);
            vh.AddTriangle(i + 3, i + 2, i + 1);
        }
    }

    private void PopulateAndTriangulateHead(VertexHelper vh, UIVertex vert, Vector2 pos, Vector2 dir)
    {
        Vector2 norm = dir.Rotate(90);

        vert.position = pos + norm * headMultiplier * thickness;
        vh.AddVert(vert);

        vert.position = pos + -norm * headMultiplier * thickness;
        vh.AddVert(vert);

        vert.position = pos + headHeight * dir * headMultiplier * thickness;
        vh.AddVert(vert);

        vh.AddTriangle(vh.currentVertCount - 1, vh.currentVertCount - 2, vh.currentVertCount - 3);
    }
}