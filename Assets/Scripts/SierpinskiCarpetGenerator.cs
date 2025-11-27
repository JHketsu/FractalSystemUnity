using UnityEngine;
using System.Collections.Generic;

public class SierpinskiCarpetGenerator : BaseFractalGenerator
{
    [Header("Generator Components")]
    public MeshFilter meshFilter;
    public MeshRenderer meshRenderer;

    public int depth = 0;
    public float initialSquareSize = 10f;
    private Color fractalColor = Color.black;

    private List<Vector3> vertices = new List<Vector3>();
    private List<int> triangles = new List<int>();

    void Start()
    {
        depth = 0;
        if (meshRenderer == null)
        {
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
        }
        else
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }
        meshRenderer.material = new Material(Shader.Find("Unlit/Color"));
        meshRenderer.material.color = fractalColor;
    }
    public override void Generate()
    {
        vertices.Clear();
        triangles.Clear();

        CarpetRecurse(Vector2.zero, initialSquareSize, depth);

        DrawMesh();
        Debug.Log("Sierpinski Carpet Generated!");
    }

    private void CarpetRecurse(Vector2 center, float size, int N)
    {
        if (N == 0)
        {
            AddSquareToMesh(center, size);
            return;
        }

        float newSize = size / 3f;

        for (int i = 0; i < 3; i++) // X 
        {
            for (int j = 0; j < 3; j++) // Y
            {
                if ((i == 1 && j != 1) || (i != 1 && j == 1))
                {
                    continue;
                }
                float offsetX = (i - 1) * newSize;
                float offsetY = (j - 1) * newSize;
                Vector2 newCenter = center + new Vector2(offsetX, offsetY);

                CarpetRecurse(newCenter, newSize, N - 1);
            }
        }
    }

    private void AddSquareToMesh(Vector2 center, float size)
    {
        float halfSize = size / 2f;

        Vector3 V1 = new Vector3(center.x - halfSize, center.y - halfSize, 0);
        Vector3 V2 = new Vector3(center.x - halfSize, center.y + halfSize, 0);
        Vector3 V3 = new Vector3(center.x + halfSize, center.y + halfSize, 0);
        Vector3 V4 = new Vector3(center.x + halfSize, center.y - halfSize, 0);

        int vertexOffset = vertices.Count;

        vertices.Add(V1); // 0
        vertices.Add(V2); // 1
        vertices.Add(V3); // 2
        vertices.Add(V4); // 3


        // Triangle 1: V1, V2, V3
        triangles.Add(vertexOffset + 0);
        triangles.Add(vertexOffset + 1);
        triangles.Add(vertexOffset + 2);

        // Triangle 2: V1, V3, V4
        triangles.Add(vertexOffset + 0);
        triangles.Add(vertexOffset + 2);
        triangles.Add(vertexOffset + 3);
    }

    private void DrawMesh()
    {
        if (vertices.Count == 0 || triangles.Count == 0)
        {
            if (meshFilter != null) meshFilter.mesh = null;
            Debug.LogError("Sierpinski Carpet 生成失败：顶点或三角形数量为零！");
            return;
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();


        if (meshFilter != null)
        {
            meshFilter.mesh = mesh;
        }

        if (meshRenderer != null && meshRenderer.sharedMaterial != null)
        {
            meshRenderer.sharedMaterial.color = Color.black;
        }
    }

    public override void StepIteration()
    {
        Debug.Log("Increasing SierpinskinCarpetGenerator Iteration");
        depth++;
        Generate();
    }

    public override void ResetGeneration()
    {
        Debug.Log("Resetting SierpinskinCarpetGenerator");
        depth = 0;
    }
    public override void UpperScale()
    {
        initialSquareSize *= 1.2f;
        Debug.Log("Increasing SierpinskinCarpetGenerator Size to " + initialSquareSize);
        Generate();
    }
    public override void LowerScale()
    {
        initialSquareSize /= 1.2f;
        Debug.Log("Decreasing SierpinskinCarpetGenerator Size to " + initialSquareSize);
        Generate();
    }

}