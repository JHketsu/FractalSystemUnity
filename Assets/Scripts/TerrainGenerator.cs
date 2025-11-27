using UnityEngine;
using System.Collections.Generic;

public class TerrainGenerator : BaseFractalGenerator
{
    [Header("Terrain Parameters")]
    [Range(1, 10)]
    public int depth = 5;
    [Range(0f, 1f)]
    public float roughness = 0.5f;
    [Range(1f, 50f)]
    public float initialHeightScale = 10f;

    [Header("Generator Components")]
    public MeshFilter meshFilter;
    public MeshRenderer meshRenderer;


    [Header("Perlin Noise Overlay")]
    public bool applyPerlinNoise = true;
    public float perlinScale = 50f;
    [Range(1,8)]
    public int octaves = 6;
    [Range(0f,1f)]
    public float persistence = 0.5f;
    public float lacunarity = 2f;
    public float perlinAmplitude = 0.5f;
    public Vector2 noiseOffset = new Vector2(100f, 100f);

    private float[,] heightMap;
    private int size;

    private void Update()
    {
        // Adjust roughness with keys (R/S)
        if (Input.GetKeyDown(KeyCode.R))
        {             roughness = Mathf.Clamp01(roughness + 0.05f);
            Debug.Log("Increased Roughness to " + roughness);
            Generate();
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            roughness = Mathf.Clamp01(roughness - 0.05f);
            Debug.Log("Decreased Roughness to " + roughness);
            Generate();
        }
    }
    public override void Generate()
    {
        if (meshFilter == null || meshRenderer == null)
        {
            Debug.LogError("MeshFilter or MeshRender is null");
            return;
        }

        size = (1 << depth) + 1; // be careful with c# exponent operator
        Debug.Log("size: " + size);
        heightMap = new float[size, size];

        int seed1 = (int)(Time.time * 1000f) % 100000;
        int seed2 = seed1 + 1;
        float[,] heightMap1 = GenerateSingleMap(size, seed1);
        float[,] heightMap2 = GenerateSingleMap(size, seed2);

        // multiply the two heightmaps
        float minH1 = GetMin(heightMap1);
        float maxH1 = GetMax(heightMap1);
        float minH2 = GetMin(heightMap2);
        float maxH2 = GetMax(heightMap2);

        for (int z = 0; z < size; z++)
        {
            for (int x = 0; x < size; x++)
            {
                float normalizedH1 = Mathf.InverseLerp(minH1, maxH1, heightMap1[x, z]);
                float normalizedH2 = Mathf.InverseLerp(minH2, maxH2, heightMap2[x, z]);
                heightMap[x, z] = normalizedH1 * normalizedH2 * initialHeightScale;
            }
        }


        // Apply Perlin Noise Overlay
        if (applyPerlinNoise)
        {
            for (int z = 0; z < size; z++)
            {
                for (int x = 0; x < size; x++)
                {
                    float noiseValue = NoiseGenerator.GeneratePerlinNoise((float)x, (float)z, perlinScale, octaves, persistence, lacunarity, noiseOffset);
                    heightMap[x, z] += noiseValue * perlinAmplitude;
                }
            }
        }

        CreateMeshFromHeightMap();
       }

    private float[,] GenerateSingleMap(int size, int seed)
    {
        Random.InitState(seed);
        float[,] map = new float[size, size];

        map[0, 0] = Random.Range(-initialHeightScale, initialHeightScale);
        map[0, size - 1] = Random.Range(-initialHeightScale, initialHeightScale);
        map[size - 1, 0] = Random.Range(-initialHeightScale, initialHeightScale);
        map[size - 1, size - 1] = Random.Range(-initialHeightScale, initialHeightScale);
        for (int i = 0; i < depth; i++)
        {
            int stepSize = (size - 1) / (1 << i);
            int halfStep = stepSize / 2;
            float currentRange = initialHeightScale * Mathf.Pow(roughness, i);
            // Diamond Step: average the corners of the square and add random perturbation
            for (int x = 0; x < size - 1; x += stepSize)
            {
                for (int y = 0; y < size - 1; y += stepSize)
                {
                    DiamondStep(map, x, y, stepSize, currentRange);
                }
            }
            // Square Step
            for (int x = 0; x < size - 1; x += halfStep)
            {
                for (int y = (x + halfStep) % stepSize; y < size - 1; y += halfStep)
                {
                    SquareStep(map, x, y, halfStep, currentRange);
                }
            }

        }
        Random.InitState((int)Time.time);
        return map;
    }
    public override void StepIteration()
    {
        Debug.Log("Increasing TerrainGenerator Iteration");
        depth++;
        Generate();
    }
    public override void ResetGeneration()
    {
        Debug.Log("Resetting TerrainGenerator");
        depth = 5;
    }
    public override void UpperScale()
    {
        initialHeightScale *= 1.2f;
        Debug.Log("Increasing TerrainGenerator Height Scale to " + initialHeightScale);
        Generate();
    }
    public override void LowerScale()
    {
        initialHeightScale /= 1.2f;
        Debug.Log("Decreasing TerrainGenerator Height Scale to " + initialHeightScale);
        Generate();
    }


    private void DiamondStep(float[,] map, int x, int y, int size, float range)
    {
        int half = size / 2;
        int centerX = x + half;
        int centerY = y + half;

        float h00 = map[x, y];
        float h01 = map[x, y + size];
        float h10 = map[x + size, y];
        float h11 = map[x + size, y + size];

        float avg = (h00 + h01 + h10 + h11) / 4f;
        map[centerX, centerY] = avg + Random.Range(-range, range);
    }

    private void SquareStep(float[,] map, int x, int y, int half, float range)
    {
        int count = 0;
        float sum = 0;
        if(y + half < size)
        {
            sum += map[x, y + half];
            count++;
        }
        if (y - half >= 0)
        {
            sum += map[x, y - half];
            count++;
        }
        if (x + half < size)
        {
            sum += map[x + half, y];
            count++;
        }
        if (x - half >= 0)
        {
            sum += map[x - half, y];
            count++;
        }

        if (count == 0)
        {
            map[x, y] = Random.Range(-range, range);
        }
        else
        {
            map[x, y] = (sum / count) + Random.Range(-range, range);
        }

    }

    private void CreateMeshFromHeightMap()
    {
        Mesh mesh = new Mesh();
        mesh.name = "GeneratedMesh";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        Vector3[] vertices = new Vector3[size * size];
        Vector2[] uv = new Vector2[size * size];
        Color[] colors = new Color[size * size];
        int[] triangles = new int[(size - 1) * (size - 1) * 6];

        float mapScale = 10f;

        float minColorHeight = float.MaxValue;
        float maxColorHeight = float.MinValue;

        // Find min and max height for color mapping
        for (int z = 0; z < size; z++)
        {
            for (int x = 0; x < size; x++)
            {
                float height = heightMap[x, z];
                if (height < minColorHeight) minColorHeight = height;
                if (height > maxColorHeight) maxColorHeight = height;
            }
        }

        // Create vertices and UVs
        for (int z = 0; z < size; z++)
        {
            for (int x = 0; x < size; x++)
            {
                int i = z * size + x;
                float height = heightMap[x, z];
                vertices[i] = new Vector3(
                    x * mapScale / size,
                    height,
                    z * mapScale / size);
                uv[i] = new Vector2((float)x / (size - 1), (float)z / (size - 1));
                float normalizedHeight = Mathf.InverseLerp(minColorHeight, maxColorHeight, height);
            }
        }

        // Create triangles
        int triIndex = 0;
        for(int z = 0; z < size - 1; z++)
        {
            for ( int x = 0; x< size - 1;x++)
            {
                int current = z * size + x;
                int nextRow = (z + 1) * size + x;

                triangles[triIndex++] = current;
                triangles[triIndex++] = nextRow;
                triangles[triIndex++] = current + 1;

                triangles[triIndex++] = current + 1;
                triangles[triIndex++] = nextRow;
                triangles[triIndex++] = nextRow + 1;
            }
        }
        // Center the mesh
        float halfWorldSize = mapScale / 2f;
        Vector3 centerOffset = new Vector3(halfWorldSize, 0, halfWorldSize);
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] -= centerOffset;
        }
        // Assign to mesh
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.mesh = mesh;
    }

    private float GetMin(float[,] map)
    {
        float min = float.MaxValue;
        int s = map.GetLength(0);
        for (int z = 0; z < s; z++)
            for (int x = 0; x < s; x++)
                if (map[x, z] < min) min = map[x, z];
        return min;
    }
    private float GetMax(float[,] map)
    {
        float max = float.MinValue;
        int s = map.GetLength(0);
        for (int z = 0; z < s; z++)
            for (int x = 0; x < s; x++)
                if (map[x, z] > max) max = map[x, z];
        return max;
    }

}
