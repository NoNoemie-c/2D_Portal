using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways, RequireComponent(typeof(CanvasRenderer))]
public sealed class LvlTransGraphic : Graphic
{
    private (Vector2 pos, float rotation, float dist)[] squares;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        UIVertex vert = UIVertex.simpleVert;
        vert.color = Color.white;

        for (int i = 0; i < squares.Length; i++)
        {
            //_MoveSquare(i, );
            drawSquare(i);
        }

        void drawSquare(int i)
        {
            //vert.position = squares[i].a;
            vh.AddVert(vert);
            //vert.position = squares[i].b;
            vh.AddVert(vert);
            //vert.position = squares[i].c;
            vh.AddVert(vert);
            //vert.position = squares[i].d;
            vh.AddVert(vert);

            int id = i * 4;
            vh.AddTriangle(id, id + 1, id + 2);
            vh.AddTriangle(id, id + 3, id + 2);
        }
    } 

    private void _MoveSquare(int i, float dist)
    {

    }
}