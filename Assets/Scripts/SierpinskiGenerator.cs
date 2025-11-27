using System.Collections.Generic;
using UnityEngine;
//using static FractalConfiguration;

public class SierpinskiGenerator : BaseFractalGenerator
{
    [Header("Generator Components")]
    public MeshFilter meshFilter;
    public MeshRenderer meshRenderer;

    private int depth = 0;
    private float initialTriangleSize = 10f; // parameter1
    private Color fractalColor = Color.black;

    //private FractalConfiguration currentConfig;

    private List<Vector3> vertices = new List<Vector3>();
    private List<int> triangles = new List<int>();

    void Start()
    {
        depth = 0;
        if (meshRenderer == null)
        {
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
        } else
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }
        meshRenderer.material = new Material(Shader.Find("Unlit/Color"));
        meshRenderer.material.color = fractalColor;
    }

    // IFractalGenerator implementation
    public override void Generate()
    {
        vertices.Clear();
        triangles.Clear();

        float L = initialTriangleSize;
        Vector2 p1 = new Vector2(0, L / Mathf.Sqrt(3));
        Vector2 p2 = new Vector2(L / 2f, -L / (2f * Mathf.Sqrt(3)));
        Vector2 p3 = new Vector2(-L / 2f, -L / (2f * Mathf.Sqrt(3)));

        Recurse(p1, p2, p3, depth);
        DrawMesh();
        Debug.Log("Sierpinski Generated!");
    }

    private void Recurse(Vector2 v1, Vector2 v2, Vector2 v3, int n)
    {
        if (n == 0)
        {
            AddTriangleToMesh(v1, v2, v3);
            return;
        }

        Vector2 m1 = (v1 + v2) / 2f;
        Vector2 m2 = (v2 + v3) / 2f;
        Vector2 m3 = (v3 + v1) / 2f;

        Recurse(v1, m1, m3, n - 1);
        Recurse(m1, v2, m2, n - 1);
        Recurse(m3, m2, v3, n - 1);

    }

    private void AddTriangleToMesh(Vector2 v1, Vector2 v2, Vector2 v3)
    {
        int vertexOffset = vertices.Count;
        vertices.Add(new Vector3(v1.x, v1.y, 0));
        vertices.Add(new Vector3(v2.x, v2.y, 0));
        vertices.Add(new Vector3(v3.x, v3.y, 0));
        triangles.Add(vertexOffset + 0); // v1
        triangles.Add(vertexOffset + 1); // v2
        triangles.Add(vertexOffset + 2); // v3
    }

    private void DrawMesh()
    {
        if (vertices.Count == 0 || triangles.Count == 0)
        {
            meshFilter.mesh = null;
            Debug.LogError("generate fail. vertices or triangles amount are 0");
            return;
        }
        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        // this is for correct render
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.mesh = mesh;
        meshRenderer.material.color = fractalColor;
    }

    public override void StepIteration()
    {
        Debug.Log("Increasing SierpinskinGenerator Iteration");
        depth++;
        Generate();
    }

    public override void ResetGeneration()
    {
        Debug.Log("Resetting SierpinskinGenerator");
        depth = 0;
    }
    public override void UpperScale()
    {
        initialTriangleSize *= 1.2f;
        Debug.Log("Increasing SierpinskinGenerator Size to " + initialTriangleSize);
        Generate();
    }
    public override void LowerScale()
    {
        initialTriangleSize /= 1.2f;
        Debug.Log("Decreasing SierpinskinGenerator Size to " + initialTriangleSize);
        Generate();
    }

}
