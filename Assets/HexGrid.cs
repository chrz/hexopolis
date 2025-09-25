using UnityEngine;
using System.Collections.Generic;

public class HexGrid : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridRadius = 2; // Creates a hex grid with radius 2 (19 hexes total)
    [Tooltip("Alternative: specify exact dimensions for rectangular hex area")]
    public bool useRectangularArea = true;
    public int gridWidth = 6;
    public int gridHeight = 6;
    public float hexSize = 1f;

    [Header("Tile Prefabs")]
    public GameObject hexTilePrefab;
    public GameObject occupiedHexPrefab;
    public GameObject unoccupiedHexPrefab;

    [Header("Debug")]
    public bool showCoordinates = true;
    public bool showGridLines = false;

    private Dictionary<HexCoordinate, HexTile> tiles = new Dictionary<HexCoordinate, HexTile>();

    void Start()
    {
        GenerateGrid();
    }

    [ContextMenu("Generate Grid")]
    public void GenerateGrid()
    {
        ClearGrid();
        CreateHexGrid();
    }

    private void ClearGrid()
    {
        // Clear existing tiles
        foreach (var tile in tiles.Values)
        {
            if (tile != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(tile.gameObject);
                }
                else
                {
                    DestroyImmediate(tile.gameObject);
                }
            }
        }
        tiles.Clear();

        // Clear any remaining child objects
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            if (Application.isPlaying)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
            else
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }
    }

    private void CreateHexGrid()
    {
        if (hexTilePrefab == null)
        {
            Debug.LogError("Hex tile prefab is not assigned!");
            return;
        }

        if (useRectangularArea)
        {
            CreateRectangularHexGrid();
        }
        else
        {
            CreateRadialHexGrid();
        }
    }

    private void CreateRectangularHexGrid()
    {
        // Create a rectangular area filled with hexes (proper hex pattern)
        int halfWidth = gridWidth / 2;
        int halfHeight = gridHeight / 2;

        for (int q = -halfWidth; q < gridWidth - halfWidth; q++)
        {
            for (int r = -halfHeight; r < gridHeight - halfHeight; r++)
            {
                HexCoordinate coord = new HexCoordinate(q, r);
                CreateHexTile(coord);
            }
        }
    }

    private void CreateRadialHexGrid()
    {
        // Create a hexagonal area with specified radius
        for (int q = -gridRadius; q <= gridRadius; q++)
        {
            int r1 = Mathf.Max(-gridRadius, -q - gridRadius);
            int r2 = Mathf.Min(gridRadius, -q + gridRadius);

            for (int r = r1; r <= r2; r++)
            {
                HexCoordinate coord = new HexCoordinate(q, r);
                CreateHexTile(coord);
            }
        }
    }

    private void CreateHexTile(HexCoordinate coordinate)
    {
        // Calculate world position
        Vector3 worldPos = coordinate.ToWorldPosition(hexSize);

        // Create tile GameObject
        GameObject tileGO = Instantiate(hexTilePrefab, worldPos, Quaternion.identity, transform);
        tileGO.name = $"Hex_{coordinate.q}_{coordinate.r}";

        // Setup HexTile component
        HexTile tile = tileGO.GetComponent<HexTile>();
        if (tile == null)
        {
            tile = tileGO.AddComponent<HexTile>();
        }

        // Assign prefabs to the tile
        tile.occupiedPrefab = occupiedHexPrefab;
        tile.unoccupiedPrefab = unoccupiedHexPrefab;

        // Initialize the tile
        tile.Initialize(coordinate, this);

        // Add to dictionary
        tiles[coordinate] = tile;

        // Add coordinate display if enabled
        if (showCoordinates)
        {
            CreateCoordinateLabel(tileGO, coordinate);
        }
    }

    private void CreateCoordinateLabel(GameObject parent, HexCoordinate coord)
    {
        GameObject labelGO = new GameObject("CoordinateLabel");
        labelGO.transform.SetParent(parent.transform);
        labelGO.transform.localPosition = Vector3.up * 0.1f; // Slightly above the hex

        TextMesh textMesh = labelGO.AddComponent<TextMesh>();
        textMesh.text = $"{coord.q},{coord.r}";
        textMesh.fontSize = 20;
        textMesh.color = Color.black;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;

        // Scale down the text
        labelGO.transform.localScale = Vector3.one * 0.1f;
    }

    // Called by HexTile when its state changes
    public void OnTileChanged(HexTile tile)
    {
        Debug.Log($"Tile at {tile.coordinate} changed to: {(tile.isOccupied ? "Occupied" : "Unoccupied")}");
    }

    // Utility methods for gameplay
    public HexTile GetTile(HexCoordinate coordinate)
    {
        tiles.TryGetValue(coordinate, out HexTile tile);
        return tile;
    }

    public bool IsValidCoordinate(HexCoordinate coordinate)
    {
        return tiles.ContainsKey(coordinate);
    }

    public List<HexTile> GetNeighbors(HexCoordinate coordinate)
    {
        List<HexTile> neighbors = new List<HexTile>();
        HexTile centerTile = GetTile(coordinate);

        if (centerTile != null)
        {
            HexCoordinate[] neighborCoords = centerTile.GetNeighborCoordinates();

            foreach (var coord in neighborCoords)
            {
                HexTile neighbor = GetTile(coord);
                if (neighbor != null)
                {
                    neighbors.Add(neighbor);
                }
            }
        }

        return neighbors;
    }

    public int GetOccupiedTileCount()
    {
        int count = 0;
        foreach (var tile in tiles.Values)
        {
            if (tile.isOccupied)
                count++;
        }
        return count;
    }

    // Debug visualization
    private void OnDrawGizmos()
    {
        if (!showGridLines) return;

        Gizmos.color = Color.yellow;

        foreach (var tile in tiles.Values)
        {
            if (tile != null)
            {
                Vector3 center = tile.transform.position;

                // Draw hex outline
                Vector3[] hexVertices = GetHexVertices(center, hexSize);
                for (int i = 0; i < hexVertices.Length; i++)
                {
                    Vector3 current = hexVertices[i];
                    Vector3 next = hexVertices[(i + 1) % hexVertices.Length];
                    Gizmos.DrawLine(current, next);
                }
            }
        }
    }

    private Vector3[] GetHexVertices(Vector3 center, float size)
    {
        Vector3[] vertices = new Vector3[6];
        for (int i = 0; i < 6; i++)
        {
            float angle = 60f * i * Mathf.Deg2Rad;
            vertices[i] = center + new Vector3(
                size * Mathf.Cos(angle),
                0,
                size * Mathf.Sin(angle)
            );
        }
        return vertices;
    }
}