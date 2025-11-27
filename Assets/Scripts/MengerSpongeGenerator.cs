using UnityEngine;
using System.Collections.Generic;

public class MengerSpongeGenerator : BaseFractalGenerator
{
    [Range(0, 4)]
    public int depth = 3;
    public float size = 27f;
    public MeshFilter meshFilter;

    private List<CombineInstance> combineInstances = new List<CombineInstance>();

    public override void Generate()
    {
        ClearPreviousMesh();
        combineInstances.Clear();

        Vector3 center = Vector3.zero;
        RecursiveSponge(depth, center, size);
        CombineMeshes();
    }
    private void ClearPreviousMesh()
    {
        if (meshFilter == null)
        {
            meshFilter = GetComponent<MeshFilter>();
            if (meshFilter == null)
            {
                meshFilter = gameObject.AddComponent<MeshFilter>();
            }
        }
        if (meshFilter.sharedMesh != null)
        {
            meshFilter.sharedMesh.Clear();
        }
        else
        {
            meshFilter.mesh = new Mesh();
        }
    }

    private void RecursiveSponge(int level, Vector3 center, float currentSize)
    {
        if (level == 0)
        {
            CreateCubeAt(center, currentSize);
            return;
        }
        float newSize = currentSize / 3f;
        for(int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                for(int z = 0; z < 3; z++)
                {
                    int centerCount = 0;
                    if (x == 1) centerCount++;
                    if (y == 1) centerCount++;
                    if (z == 1) centerCount++;
                    if(centerCount >= 2)
                    {
                        continue; // Skip center cubes
                    }
                    float newX = center.x + (x - 1) * newSize;
                    float newY = center.y + (y - 1) * newSize;
                    float newZ = center.z + (z - 1) * newSize;
                    Vector3 newCenter = new Vector3(newX, newY, newZ);
                    RecursiveSponge(level - 1, newCenter, newSize);
                }
            }
        }
    }
    public override void StepIteration()
    {
        if (depth >= 4)
        {
            Debug.LogWarning("Maximum depth reached for Menger Sponge.");
            return;
        }
        Debug.Log("Increasing MengerSpongeGenerator Iteration");
        depth++;
        Generate();
    }
    public override void ResetGeneration()
    {
        Debug.Log("Resetting MengerSpongeGenerator");
        depth = 0;
    }
    public override void UpperScale()
    {
        size *= 1.2f;
        Debug.Log("Increasing MengerSpongeGenerator Size to " + size);
        Generate();
    }
    public override void LowerScale()
    {
        size /= 1.2f;
        Debug.Log("Decreasing MengerSpongeGenerator Size to " + size);
        Generate();
    }
    private void CreateCubeAt(Vector3 center, float size)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Mesh cubeMesh = cube.GetComponent<MeshFilter>().sharedMesh;

        Matrix4x4 matrix = Matrix4x4.TRS(
            center, 
            Quaternion.identity, 
            Vector3.one * size
        );

        CombineInstance combineInstance = new CombineInstance();
        combineInstance.mesh =cubeMesh;
        combineInstance.transform = matrix;
        combineInstances.Add(combineInstance);
        DestroyImmediate(cube);
    }

    private void CombineMeshes()
    {
        Mesh combinedMesh = new Mesh();
        combinedMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; // Support large meshes
        if (combineInstances.Count == 0)
        {
            Debug.LogWarning("No meshes to combine.");
            return;
        }

        combinedMesh.CombineMeshes(combineInstances.ToArray(), true, true);
        combinedMesh.RecalculateNormals();
        combinedMesh.RecalculateBounds();

        meshFilter.mesh = combinedMesh;
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null && renderer.sharedMaterial == null)
        {
            // 使用一个简单的白色材质来显示海绵
            renderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            renderer.sharedMaterial.color = Color.white;
        }
    }
}
