using UnityEngine;
 
public class M6Les2 : MonoBehaviour
{
    [SerializeField]Transform[] points;
    [SerializeField]GameObject ball;
    [SerializeField]PLine pline;
    [SerializeField]GVector[] vectors;
    Matrix3x3 matrix3X3;
 
    private Vector3 velocity = new Vector3(4,3,0);
    Vector3 normal, tangent;
 
    Vector2 minScreen, maxScreen;
 
    SpriteRenderer ballRenderer;
    void Start()
    {
        minScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
        maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        ballRenderer = ball.GetComponent<SpriteRenderer>();
    }
 
    void Update()
    {
        ball.transform.position += velocity * Time.deltaTime;
 
        if(ball.transform.position.x < minScreen.x || ball.transform.position.x > maxScreen.x)
        {
            velocity.x *= -1;
        }
        if(ball.transform.position.y < minScreen.y || ball.transform.position.y > maxScreen.y)
        {
            velocity.y *= -1;
        }
 
        pline.supportVector = points[0].position;
        pline.directionVector = points[1].position - points[0].position;
 
        matrix3X3 = new Matrix3x3(points[0].position.x, points[1].position.x, ball.transform.position.x,
                                  points[0].position.y, points[1].position.y, ball.transform.position.y,
                                  1,1,1);
        //Debug.Log("Determinant: " + matrix3X3.Determinant());
 
        if(matrix3X3.Determinant() > 0)
        {
            ballRenderer.color = Color.red;
        }
        else if (matrix3X3.Determinant() < 0)
        {
            ballRenderer.color = Color.green;
        }
        else
        {
            ballRenderer.color = Color.white;
        }
 
        vectors[0].transform.position = ball.transform.position;
        vectors[0].vector = velocity * 0.3f;
 
        vectors[1].transform.position = ball.transform.position;
        vectors[2].transform.position = ball.transform.position;
 
        tangent = pline.directionVector.normalized;
        normal = new Vector3(-tangent.y, tangent.x, 0);

        normal *= Vector3.Dot(velocity, normal);
        tangent *= Vector3.Dot(velocity, tangent);
 
        vectors[1].vector = normal;
        vectors[2].vector = tangent;

        if (matrix3X3.Determinant() < 0)
        {
            velocity = tangent - normal;
        }
    }
}
 