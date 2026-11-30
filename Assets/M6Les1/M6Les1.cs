using System;
using Unity.VisualScripting;
using UnityEngine;
 
public class M6Les1 : MonoBehaviour
{
    [SerializeField] private Transform[] Points;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private MeshFilter meshFilter;
 
    Mesh mesh;
    Matrix3x3 matrix;
 
    void Start()
    {
        matrix = new Matrix3x3(0, 0, 0, 0, 0, 0, 0, 0, 0);
        mesh = new Mesh();
        meshFilter.mesh = mesh;
    }
 
    void Update()
    {
        mesh.vertices = new Vector3[] { Points[0].position, Points[1].position, Points[2].position};
        mesh.triangles = new int[] {0, 1, 2};
        mesh.RecalculateNormals();
       
    }
}