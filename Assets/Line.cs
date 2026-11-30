using UnityEngine;

public class Line : MonoBehaviour
{
[SerializeField] LineRenderer lineRenderer;
    public Vector3 supportVector;
    public Vector3 directionVector;
    public float parameter;

    void Update()
    {
        directionVector.Normalize();
        lineRenderer.SetPosition(0, supportVector - 20 * directionVector);
        lineRenderer.SetPosition(1, supportVector + 20 * directionVector);
    }
}
