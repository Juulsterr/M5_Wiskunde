using UnityEngine;

public class Les7 : MonoBehaviour
{
    float angle;
    float magnitude;
    [SerializeField] Transform A;
    [SerializeField] GVector[] vectors;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vectors[1].vector = new Vector3(1, 0, 0);
        vectors[2].vector = new Vector3(0, 1, 0);
    }

    // Update is called once per frame
    void Update()
    {
        vectors[0].vector = A.position;
        angle = Mathf.Atan2(vectors[0].vector.y, vectors[0].vector.x);
        magnitude = vectors[0].vector.magnitude;

        vectors[1].vector = new Vector3(magnitude * Mathf.Cos(angle), 0, 0);
        vectors[2].vector = new Vector3(0, magnitude * Mathf.Sin(angle), 0);
    }
}
