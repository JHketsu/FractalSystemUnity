using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class TetraCircleGenerator : BaseFractalGenerator
{
    public GameObject circlePrefab; // ?
    public int depth = 0;
    public float initialRadius = 5f;
    private struct Circle
    {
        public float k;
        public Vector2 center;
        public float Radius => 1f / k;
    }
    private List<Circle> circles = new List<Circle>();

    public override void Generate()
    {
        circles.Clear();
        Circle initialCircle = new Circle()
        {
            k = 1f / initialRadius,
            center = new Vector2(0f, 0f)
        };
        circles.Add(initialCircle); // ?
        RecurseTetraCircle(initialCircle, depth);
        DrawCircles();
    }

    public override void StepIteration()
    {
        Debug.Log("Increasing TetraCircleGenerator Iteration");
        depth++;
        Generate();
    }

    public override void ResetGeneration()
    {
        Debug.Log("Resetting TetraCircleGenerator");
        depth = 0;
    }
    public override void UpperScale()
    {
        initialRadius *= 1.2f;
        Debug.Log("Increasing TetraCircleGenerator Size to " + initialRadius);
        Generate();
    }
    public override void LowerScale()
    {
        initialRadius /= 1.2f;
        Debug.Log("Decreasing TetraCircleGenerator Size to " + initialRadius);
        Generate();
    }

    private void RecurseTetraCircle(Circle parentCircle, int n)
    {
        if (n == 0) return;
        // Calculate positions for 4 new circles
        float newK = parentCircle.k * 2f; // ?
        float newRadius = 1f / newK;
        float distance = parentCircle.Radius;
        
        for (int i = 0; i < 4; i++)
        {
            float startAngle = 0; // to be public in the future
            float angleDeg = startAngle + i * 90f;
            float angleRad = angleDeg * Mathf.Deg2Rad;

            Vector2 offset = new Vector2(
                distance * Mathf.Cos(angleRad),
                distance * Mathf.Sin(angleRad)
            );
            Debug.Log($"Circle {i}: angle {angleDeg}°, offset {offset}");

            Circle childCircle = new Circle()
            {
                k = newK,
                center = parentCircle.center + offset
            };

            circles.Add(childCircle);
            RecurseTetraCircle(childCircle, n - 1);
        }
    }

    private void DrawCircles()
    {
        int childCount = transform.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
        if (circlePrefab == null)
        {
            Debug.LogError("Circle Prefab is not assigned!");
            return;
        }
        foreach (var circle in circles)
        {
            Debug.Log($"Drawing circle at {circle.center} with radius {circle.Radius}");
            GameObject circleInstance = Instantiate(
                circlePrefab,
                new Vector3(circle.center.x, circle.center.y, 0f),
                Quaternion.identity,
                transform
            );
            CircleDrawer drawer = circleInstance.GetComponent<CircleDrawer>();
            if (drawer != null)
            {
                drawer.SetRadius(circle.Radius);
            }
            else
            {
                Debug.LogError("Circle Prefab does not have a CircleDrawer component!");
            }
        }
    }
}
