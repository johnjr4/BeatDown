using UnityEngine;

[System.Serializable]
public class BezierCurve2D
{
    public Transform p0, p1, p2, p3;

    public Vector2 GetPoint(float t)
    {
        Vector2 a = Vector2.Lerp(p0.position, p1.position, t);

        Vector2 b = Vector2.Lerp(p1.position, p2.position, t);
        Vector2 c = Vector2.Lerp(p2.position, p3.position, t);

        Vector2 d = Vector2.Lerp(a, b, t);
        Vector2 e = Vector2.Lerp(b, c, t);

        return Vector2.Lerp(d, e, t);
    }
}
