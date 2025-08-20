using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
[ExecuteAlways]
public class BezierCurveRenderer2D : MonoBehaviour
{
    [SerializeField] private BezierCurve2D bezierCurve;
    
    [Range(1,100)]
    [SerializeField] private int segmentCount = 50;

    private LineRenderer lineRenderer;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        // Make LineRenderer work in 2D
        SetUpLineRenderer();
        lineRenderer.useWorldSpace = true;
        lineRenderer.alignment = LineAlignment.TransformZ;
    }

    private void OnValidate()
    {
        SetUpLineRenderer();
    }

    void SetUpLineRenderer()
    {
        if (lineRenderer != null)
            lineRenderer.positionCount = segmentCount + 1;
    }

    void Update()
    {
        if (bezierCurve == null) return;

        for (int i = 0; i <= segmentCount; i++)
        {
            float t = i / (float)segmentCount;
            Vector2 point = bezierCurve.GetPoint(t);
            lineRenderer.SetPosition(i, new Vector3(point.x, point.y, 0f)); // Z = 0 for 2D
        }
    }
}
