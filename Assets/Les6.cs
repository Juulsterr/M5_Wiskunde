using UnityEngine;
 
public class Les6 : MonoBehaviour
{
    [SerializeField] Transform PointA;
    [SerializeField] Transform PointB;
    [SerializeField] PLine line1;
    [SerializeField] GVector vector;
 
    Matrix2x2 m;
    void Start()
    {
       
    }
 
    // Update is called once per frame
    void Update()
    {
        m = new Matrix2x2(0, -1, 1, 0);
        line1.supportVector = PointA.position;
        line1.directionVector = (PointB.position - PointA.position).normalized ;
       
        vector.vector = line1.directionVector;
        vector.transform.position = PointA.position + 0.5f * (PointB.position - PointA.position);
 
        vector.vector = m.Multiply(line1.directionVector);
    }
}