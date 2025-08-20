using UnityEngine;

[ExecuteAlways]
public class BezierGizmos2D : MonoBehaviour
{
    public BezierCurve2D bezierCurve;
    public int segments = 30;
    public Color curveColor = Color.green;

    void OnDrawGizmos()
    {
        if (bezierCurve == null || bezierCurve.p0 == null) return;

        Gizmos.color = curveColor;
        Vector2 prev = bezierCurve.GetPoint(0f);

        for (int i = 1; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector2 point = bezierCurve.GetPoint(t);
            Gizmos.DrawLine(prev, point);
            prev = point;
        }
    }
}
