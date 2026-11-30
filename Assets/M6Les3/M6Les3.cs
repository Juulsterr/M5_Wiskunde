using System;
using UnityEngine;
 
public class M6Les3 : MonoBehaviour
{
    [SerializeField] Transform rocket;
 
    Vector3 velocity;
    Vector3 acceleration;
    void Start()
    {
        velocity = new Vector3(1.5f, 0, 0);
    }
 
    void Update()
    {
        float distance = Vector3.Distance(rocket.position, Vector3.zero);
        acceleration = -2 * rocket.position / (distance * distance);
 
        rocket.transform.right = velocity;
 
        velocity += acceleration * Time.deltaTime;
        rocket.position += velocity * Time.deltaTime;
    }
}