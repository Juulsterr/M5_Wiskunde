using UnityEngine;

public class Les4 : MonoBehaviour
{
    public Matrix2x2 ReflectInAxis;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ReflectInAxis = new Matrix2x2(1, 0, 0, -1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
