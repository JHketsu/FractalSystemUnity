using System.Collections.Generic;
using UnityEngine;

public class KochGenerator : BaseFractalGenerator
{
    [Header("Parameters")]
    public int iterations = 0; // step by step
    public float length = 10f;
    public float angle = 60f;
    [Header("Drawing Components")]
    public LineRenderer line;
    public Color lineColor = Color.black;
    public float lineWidth = 0.1f;

    private List<Vector2> currentVerticles = new List<Vector2>();
    
    void Start()
    {
        if (line == null)
        {
            line = gameObject.AddComponent<LineRenderer>();
        }
        else
        {
            line = gameObject.GetComponent<LineRenderer>();
        }
        // Configure LineRenderer
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.startColor = lineColor;
        line.endColor = lineColor;
    }


    public override void Generate()
    {
        currentVerticles.Clear();
        Vector2 p1 = new Vector2(0, length / Mathf.Sqrt(3));
        Vector2 p2 = new Vector2(length / 2, -length / (2 * Mathf.Sqrt(3)));
        Vector2 p3 = new Vector2(-length / 2, -length / (2 * Mathf.Sqrt(3)));

        // recursive generation
        RecursiveGeneration(p1, p2, iterations);
        RecursiveGeneration(p2, p3, iterations);
        RecursiveGeneration(p3, p1, iterations);

        // Finalize LineRenderer
        DrawLines();
        Debug.Log("Koch Snow Generated!");

    }

    private void RecursiveGeneration(Vector2 start, Vector2 end, int n)
    {
        // Base case
        if (n == 0)
        {
            Debug.Log("Adding point: " + start);
            currentVerticles.Add(start);
            return;
        }
        // recursive steps
        // start to end division into 5 points 4 segments
        Vector2 mid1 = Vector2.Lerp(start, end, 1f / 3f);
        Vector2 mid3 = Vector2.Lerp(start, end, 2f / 3f);
        // calculate peak point: R(x,y,θ) = (x * cosθ - y * sinθ, x * sinθ + y * cosθ)
        Vector2 segment = mid3 - mid1;
        float rad = angle * Mathf.Deg2Rad;
        Vector2 mid2 = mid1 + new Vector2(
            segment.x * Mathf.Cos(rad) - segment.y * Mathf.Sin(rad),
            segment.x * Mathf.Sin(rad) + segment.y * Mathf.Cos(rad)
        );
        // continued recursion
        // follow the sequence is important
        RecursiveGeneration(start, mid1, n - 1);
        RecursiveGeneration(mid1, mid2, n - 1);
        RecursiveGeneration(mid2, mid3, n - 1);
        RecursiveGeneration(mid3, end, n - 1);
    }

    private void DrawLines()
    {
        if (currentVerticles.Count == 0) return;
        Vector3[] positions = new Vector3[currentVerticles.Count];
        for (int i = 0; i < currentVerticles.Count; i++)
        {
            positions[i] = new Vector3(currentVerticles[i].x, 
                                       currentVerticles[i].y, 
                                       0);
        }
        line.positionCount = positions.Length;
        line.SetPositions(positions);
        line.loop = true; // Close the shape
    }

    public override void StepIteration()
    {
        Debug.Log("Increasing KochGenerator Iteration");
        iterations++;
        Generate();
    }

    public override void ResetGeneration()
    {
        Debug.Log("Resetting KochGenerator");
        iterations = 0;
    }
    public override void UpperScale()
    {
        length *= 1.2f;
        Debug.Log("Increasing KochGenerator Length to " + length);
        Generate();
    }
    public override void LowerScale()
    {
        length /= 1.2f;
        Debug.Log("Decreasing KochGenerator Length to " + length);
        Generate();
    }
}
