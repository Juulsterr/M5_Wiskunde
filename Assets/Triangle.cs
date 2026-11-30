using UnityEngine;

public class Triangle : MonoBehaviour
{
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;
    [SerializeField] Transform pointC;

    [SerializeField] LineRenderer lr;

    Gradient rainbowGradient;

    void Start()
    {
        
    }

    void Update()
    {
        lr.SetPosition(0, pointA.localPosition);
        lr.SetPosition(1, pointB.localPosition);
        lr.SetPosition(2, pointC.localPosition);
        lr.SetPosition(3, pointA.localPosition);
        rainbowGradient = CreateRainbowGradient(Mathf.Repeat(pointA.position.x * 0.25f, 1f));
        lr.colorGradient = rainbowGradient;

        SetPointColor(pointA);
        SetPointColor(pointB);
        SetPointColor(pointC);
    }

    void SetPointColor(Transform point)
    {
        Color color = GetClosestLineColor(point.localPosition);
        Renderer pointRenderer = point.GetComponent<Renderer>();
        if (pointRenderer != null)
        {
            pointRenderer.material.color = color;
        }

    }

    Color GetClosestLineColor(Vector3 point)
    {
        Vector3[] linePoints =
        {
            pointA.localPosition,
            pointB.localPosition,
            pointC.localPosition,
            pointA.localPosition
        };

        float totalLength = 0f;
        for (int index = 0; index < linePoints.Length - 1; index++)
        {
            totalLength += Vector3.Distance(linePoints[index], linePoints[index + 1]);
        }

        if (totalLength <= Mathf.Epsilon)
        {
            return rainbowGradient.Evaluate(0f);
        }

        float distanceAlongLine = 0f;
        float closestDistance = float.PositiveInfinity;
        float closestGradientPosition = 0f;

        for (int index = 0; index < linePoints.Length - 1; index++)
        {
            Vector3 start = linePoints[index];
            Vector3 end = linePoints[index + 1];
            Vector3 segment = end - start;
            float segmentLength = segment.magnitude;
            if (segmentLength <= Mathf.Epsilon)
            {
                continue;
            }

            float segmentPosition = Mathf.Clamp01(Vector3.Dot(point - start, segment) / (segmentLength * segmentLength));
            Vector3 closestPoint = start + segment * segmentPosition;
            float distanceToPoint = Vector3.Distance(point, closestPoint);

            if (distanceToPoint < closestDistance)
            {
                closestDistance = distanceToPoint;
                closestGradientPosition = (distanceAlongLine + segmentLength * segmentPosition) / totalLength;
            }

            distanceAlongLine += segmentLength;
        }

        return rainbowGradient.Evaluate(closestGradientPosition);
    }

    Gradient CreateRainbowGradient(float hueOffset)
    {
        float[] positions = { 0f, 0.14f, 0.28f, 0.42f, 0.57f, 0.71f, 0.86f, 1f };
        GradientColorKey[] colorKeys = new GradientColorKey[positions.Length];

        for (int index = 0; index < positions.Length; index++)
        {
            float hue = Mathf.Repeat(positions[index] + hueOffset, 1f);
            colorKeys[index] = new GradientColorKey(Color.HSVToRGB(hue, 1f, 1f), positions[index]);
        }

        return new Gradient
        {
            colorKeys = colorKeys,
            alphaKeys = new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 1f)
            }
        };
    }
}
