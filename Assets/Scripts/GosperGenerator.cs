using UnityEngine;
using System.Collections.Generic;
using System.Text;

public class GosperGenerator : BaseFractalGenerator
{
    [Header("L-System Parameters")]
    [Range(0, 5)]
    public int depth = 0;

    [Header("Geometry Parameters")]
    public float length = 5f;
    public float angle = 60f;
    public float initialRotation = 0f;

    [Header("Generator Components")]
    public LineRenderer lineRenderer;
    public Color lineColor = Color.blue;
    public float lineWidth = 0.1f;

    private string currentSequence;
    private Dictionary<char, string> rules = new Dictionary<char, string>()
    {
        { 'A', "A-B+A" },
        { 'B', "B-A+B" }
    };
    private const string axiom = "A+B+A+B+A+B";
    // above is gosper island , gosper curve L-system as follows:
    // Axiom: A
    // Rules:
    // A -> A+B++B-A--AA-B+
    // B -> -A+BB++B+A--A-B
    public override void Generate()
    {
        if (lineRenderer == null)
        {
            Debug.LogError("LineRenderer component is not assigned.");
            return;
        }
        // Configure LineRenderer
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
        currentSequence = ApplyRules(axiom, depth);
        DrawFromSequence(currentSequence, depth); // ?

    }
    public override void StepIteration()
    {
        Debug.Log("Increasing GosperGenerator Iteration");
        depth++;
        Generate();
    }
    public override void ResetGeneration()
    {
        Debug.Log("Resetting GosperGenerator");
        depth = 0;
    }

    public override void UpperScale()
    {
        length *= 1.2f;
        Debug.Log("Increasing GosperGenerator Length to " + length);
        Generate();
    }
    public override void LowerScale()
    {
        length /= 1.2f;
        Debug.Log("Decreasing GosperGenerator Length to " + length);
        Generate();
    }

    private string ApplyRules(string start, int n)
    {
        string current = start;
        for (int i = 0; i < n; i++)
        {
            StringBuilder next = new StringBuilder();
            foreach (char c in current)
            {
                if (rules.ContainsKey(c))
                {
                    next.Append(rules[c]); // replace according to rules
                }
                else
                {
                    next.Append(c); // maintain characters without rules
                }
            }
            current = next.ToString();
        }
        return current;
    }
    private void DrawFromSequence(string sequence, int n)
    {
        List<Vector3> points = new List<Vector3>();

        Vector3 currentPosition = Vector3.zero;
        float currentAngle = initialRotation;

        float scaleFactor = Mathf.Pow(Mathf.Sqrt(7f), n);
        float newLength = length / scaleFactor; // Scale length based on depth

        points.Add(currentPosition);

        foreach (char c in sequence)
        {
            switch (c)
            {
                case 'A':
                case 'B':
                    // Move forward and draw
                    Vector3 direction = new Vector3(
                        Mathf.Cos(currentAngle * Mathf.Deg2Rad),
                        Mathf.Sin(currentAngle * Mathf.Deg2Rad),
                        0
                    );
                    currentPosition += direction * newLength;
                    points.Add(currentPosition);
                    break;
                case '+':
                    currentAngle -= angle; // Turn right 60
                    break;
                case '-':
                    currentAngle += angle; // Turn left 60
                    break;
                default:
                    Debug.LogWarning("Unknown character in sequence: " + c);
                    break;
            }
        }

        if (points.Count > 0)
        {
            Vector3 center = CalculateCenter(points);
            for (int i = 0; i < points.Count; i++)
            {
                points[i] -= center; // Center the fractal
            }
            lineRenderer.positionCount = points.Count;
            lineRenderer.SetPositions(points.ToArray());
        }
    }

    private Vector3 CalculateCenter(List<Vector3> points)
    {
        Vector3 min = points[0];
        Vector3 max = points[0];
        foreach (Vector3 p in points)
        {
            min = Vector3.Min(min, p);
            max = Vector3.Max(max, p);
        }
        return (min + max) / 2f;
    }
}
