using UnityEngine;
using UnityEngine.UI;

// Draws a convex island or a round ball and tests clicks against its outline.
[RequireComponent(typeof(CanvasRenderer))]
public class IslandShape : MaskableGraphic, ICanvasRaycastFilter
{
    public int sides = 9;
    public float variation = 0.18f;
    public float rotation;
    public Color rim = Color.gray;
    public float border = 0.06f;

    private Vector2 Vertex(int index)
    {
        float a = index * 2f * Mathf.PI / sides + rotation;
        float radius = 1f - variation * (0.5f + 0.5f * Mathf.Sin(a * 3f + rotation));
        return Vector2.Scale(new Vector2(Mathf.Cos(a), Mathf.Sin(a)), rectTransform.rect.size * (0.5f * radius));
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        mesh.AddVert(Vector3.zero, color, Vector2.zero);
        for (int i = 0; i < sides; i++)
        {
            Vector2 v = Vertex(i);
            mesh.AddVert(v * (1f - border), color, Vector2.zero);
            mesh.AddVert(v, rim, Vector2.zero);
        }
        for (int i = 0; i < sides; i++)
        {
            int a = 1 + i * 2, b = 1 + (i + 1) % sides * 2;
            mesh.AddTriangle(0, b, a);
            mesh.AddTriangle(a, b, b + 1);
            mesh.AddTriangle(a, b + 1, a + 1);
        }
    }

    public bool IsRaycastLocationValid(Vector2 point, Camera camera)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, point, camera, out var local);
        bool inside = false;
        for (int i = 0, j = sides - 1; i < sides; j = i++)
        {
            Vector2 a = Vertex(i), b = Vertex(j);
            if ((a.y > local.y) != (b.y > local.y) &&
                local.x < (b.x - a.x) * (local.y - a.y) / (b.y - a.y) + a.x)
                inside = !inside;
        }
        return inside;
    }
}
