using System;
using UnityEngine;
 
public class Les8 : MonoBehaviour
{
    [SerializeField] Transform[] Points;
    [SerializeField] PLine[] lines;
    [SerializeField] GVector[] Vectors;
 
    void Start()
    {
        lines[0].setColor(Color.red);
        lines[1].setColor(Color.yellow);
    }
 
    void Update()
    {
        Vectors[0].transform.position = Points[0].position;
        Vectors[0].vector = Points[1].position - Points[0].position;
       
        lines[0].supportVector = Points[0].position;
        lines[0].directionVector = (Points[2].position - Points[0].position).normalized;
 
        lines[1].supportVector = Points[0].position;
        lines[1].directionVector = new Vector3( - lines[0].directionVector.y, lines[0].directionVector.x, 0).normalized;
 
        Vectors[1].transform.position = Points[0].position;
        Vectors[2].transform.position = Points[0].position;
       
        Vectors[1].vector = lines[0].directionVector;
        Vectors[2].vector = lines[1].directionVector;
 
        Vectors[1].vector = Vectors[1].vector * Vector3.Dot(Vectors[0].vector , Vectors[1].vector);  
        Vectors[2].vector = Vectors[2].vector * Vector3.Dot(Vectors[0].vector , Vectors[2].vector);  
    }
}