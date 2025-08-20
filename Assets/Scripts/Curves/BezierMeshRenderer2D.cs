using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BezierMeshRenderer2D : MonoBehaviour
{
    [Header("Curve Points")]
    public Transform p0;
    public Transform p1;
    public Transform p2;
    public Transform p3;

    [Header("Rendering")]
    public float lineWidth = 0.1f;
    public int segments = 64;
    public int endCapSegments = 8;
    public float feathering = 0.02f;

    private Mesh mesh;

    void Awake()
    {
        mesh = new Mesh();
        mesh.name = "BezierCurveMesh";
        GetComponent<MeshFilter>().mesh = mesh;
    }

    void Update()
    {
        GenerateMesh();
    }

    Vector2 GetPoint(float t)
    {
        Vector2 a = Vector2.Lerp(p0.position, p1.position, t);
        Vector2 b = Vector2.Lerp(p1.position, p2.position, t);
        Vector2 c = Vector2.Lerp(p2.position, p3.position, t);

        Vector2 d = Vector2.Lerp(a, b, t);
        Vector2 e = Vector2.Lerp(b, c, t);

        return Vector2.Lerp(d, e, t);
    }

    Vector2 GetTangent(float t)
    {
        return
            3 * Mathf.Pow(1 - t, 2) * (p1.position - p0.position) +
            6 * (1 - t) * t * (p2.position - p1.position) +
            3 * Mathf.Pow(t, 2) * (p3.position - p2.position);
    }

    void GenerateMesh()
    {
        mesh.Clear();

        List<Vector3> vertices = new List<Vector3>();
        List<Color> colors = new List<Color>();
        List<int> triangles = new List<int>();

        float halfWidth = lineWidth / 2f;

        // Main curve strip
        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector2 point = GetPoint(t);
            Vector2 tangent = GetTangent(t).normalized;
            Vector2 normal = new Vector2(-tangent.y, tangent.x);

            Vector3 inner = point + normal * (halfWidth - feathering);
            Vector3 outer = point + normal * (halfWidth + feathering);
            Vector3 innerOpp = point - normal * (halfWidth - feathering);
            Vector3 outerOpp = point - normal * (halfWidth + feathering);

            // Top side
            vertices.Add(outer);
            vertices.Add(inner);
            colors.Add(new Color(1, 1, 1, 0)); // Outer (feathered)
            colors.Add(Color.white);          // Inner (solid)

            // Bottom side
            vertices.Add(innerOpp);
            vertices.Add(outerOpp);
            colors.Add(Color.white);          // Inner (solid)
            colors.Add(new Color(1, 1, 1, 0)); // Outer (feathered)

            if (i < segments)
            {
                int idx = i * 4;

                // Top strip
                triangles.Add(idx);
                triangles.Add(idx + 1);
                triangles.Add(idx + 5);

                triangles.Add(idx);
                triangles.Add(idx + 5);
                triangles.Add(idx + 4);

                // Bottom strip
                triangles.Add(idx + 2);
                triangles.Add(idx + 3);
                triangles.Add(idx + 7);

                triangles.Add(idx + 2);
                triangles.Add(idx + 7);
                triangles.Add(idx + 6);
            }
        }

        // Optional: Rounded end caps
        AddEndCap(vertices, colors, triangles, GetPoint(0f), -GetTangent(0f).normalized, true);
        AddEndCap(vertices, colors, triangles, GetPoint(1f), GetTangent(1f).normalized, false);

        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
    }

    void AddEndCap(List<Vector3> vertices, List<Color> colors, List<int> triangles, Vector2 center, Vector2 dir, bool startCap)
    {
        float radius = lineWidth / 2f + feathering;
        Vector2 normal = new Vector2(-dir.y, dir.x);

        int baseIndex = vertices.Count;
        vertices.Add(center);
        colors.Add(Color.white);

        for (int i = 0; i <= endCapSegments; i++)
        {
            float angle = Mathf.PI * i / endCapSegments;
            if (!startCap) angle += Mathf.PI;

            Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            vertices.Add(center + offset);
            colors.Add(new Color(1, 1, 1, 0));

            if (i > 0)
            {
                triangles.Add(baseIndex);
                triangles.Add(baseIndex + i);
                triangles.Add(baseIndex + i + 1);
            }
        }
    }
}
