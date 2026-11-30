using UnityEngine;

public class PLine : MonoBehaviour
{
[SerializeField] LineRenderer lineRenderer;
    public Vector3 supportVector;
    public Vector3 directionVector;
    public float parameter;
    public Color LineColor = Color.white;

    public void Start()
    {
        lineRenderer.startColor = LineColor;
        lineRenderer.endColor = LineColor;
    }

    public Vector3 IntersectionPoint(PLine otherLine)
    {
        Matrix2x2 matrix = new Matrix2x2(directionVector.x, -otherLine.directionVector.x, directionVector.y, -otherLine.directionVector.y);
        float determinant = matrix.Determinant();

        if (determinant == 0)
        {
            Debug.Log("Lines are parallel, no intersection point.");
            return Vector3.zero;
        }

        float a = otherLine.supportVector.x - supportVector.x;
        float b = otherLine.supportVector.y - supportVector.y;

        float c = -otherLine.directionVector.x;
        float d = -otherLine.directionVector.y;

        Matrix2x2 matrix2x2 = new Matrix2x2(a, c, b, d);
        float t1 = matrix2x2.Determinant() / determinant;

        Vector3 intersection = supportVector + t1 * directionVector;
        return intersection;
    }

    void Update()
    {
        directionVector.Normalize();
        lineRenderer.SetPosition(0, supportVector - 20 * directionVector);
        lineRenderer.SetPosition(1, supportVector + 20 * directionVector);
    }
    public void setColor(Color color)
    {
        lineRenderer.startColor = color;
        lineRenderer.endColor = color;
    }
}
