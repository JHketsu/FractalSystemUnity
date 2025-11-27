using UnityEngine;

public class CircleDrawer : MonoBehaviour
{
    private LineRenderer lr;
    //private SpriteRenderer sr;
    private int segments = 100;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        //sr = GetComponent<SpriteRenderer>();
        if (lr == null)
        {
            Debug.LogError("CircleDrawer requires a LineRenderer component!");
            enabled = false;
        }
        //if (sr == null)
        //{
        //    Debug.LogError("CircleDrawer requires a SpriteRenderer component!");
        //}
        lr.useWorldSpace = false;
        //sr.color = Color.white;
    }

    public void SetRadius(float radius)
    {
        if (lr == null) return;
        float scale = radius; // Diameter
        //sr.transform.localScale = new Vector3(scale, scale, 1f);

        lr.positionCount = segments + 1;
        lr.loop = true;
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;
        lr.startColor = Color.black;
        lr.endColor = Color.black;

        Vector3[] points = new Vector3[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * 2f * Mathf.PI / segments;
            float x = radius * Mathf.Cos(angle);
            float y = radius * Mathf.Sin(angle);
            points[i] = new Vector3(x, y, 0f);
        }
        lr.SetPositions(points);
    }
}
