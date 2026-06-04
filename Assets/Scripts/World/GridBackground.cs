using UnityEngine;

public sealed class GridBackground : MonoBehaviour
{
    [SerializeField] private int horizontalCellCount = 20;
    [SerializeField] private int verticalCellCount = 12;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float lineWidth = 0.015f;
    [SerializeField] private Color lineColor = new Color(0.86f, 0.86f, 0.86f, 1f);

    private Material lineMaterial;

    private void Awake()
    {
        BuildGrid();
    }

    private void BuildGrid()
    {
        ClearExistingLines();

        float halfWidth = horizontalCellCount * cellSize * 0.5f;
        float halfHeight = verticalCellCount * cellSize * 0.5f;

        for (int x = 0; x <= horizontalCellCount; x++)
        {
            float xPosition = -halfWidth + (x * cellSize);
            CreateLine(
                $"VerticalLine_{x:00}",
                new Vector3(xPosition, -halfHeight, 0f),
                new Vector3(xPosition, halfHeight, 0f));
        }

        for (int y = 0; y <= verticalCellCount; y++)
        {
            float yPosition = -halfHeight + (y * cellSize);
            CreateLine(
                $"HorizontalLine_{y:00}",
                new Vector3(-halfWidth, yPosition, 0f),
                new Vector3(halfWidth, yPosition, 0f));
        }
    }

    private void ClearExistingLines()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    private void CreateLine(string lineName, Vector3 start, Vector3 end)
    {
        var lineObject = new GameObject(lineName);
        lineObject.transform.SetParent(transform, false);

        var lineRenderer = lineObject.AddComponent<LineRenderer>();
        lineRenderer.useWorldSpace = false;
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
        lineRenderer.sortingOrder = -100;
        lineRenderer.sharedMaterial = GetLineMaterial();
    }

    private Material GetLineMaterial()
    {
        if (lineMaterial != null)
        {
            return lineMaterial;
        }

        lineMaterial = new Material(Shader.Find("Sprites/Default"))
        {
            color = lineColor
        };

        return lineMaterial;
    }
}
