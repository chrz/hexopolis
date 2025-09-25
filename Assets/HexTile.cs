using UnityEngine;

public class HexTile : MonoBehaviour
{
    [Header("Tile Settings")]
    public HexCoordinate coordinate;
    public bool isOccupied = false;

    [Header("Prefab References")]
    public GameObject occupiedPrefab;
    public GameObject unoccupiedPrefab;

    private HexGrid hexGrid;
    private GameObject currentVisual;

    public void Initialize(HexCoordinate coord, HexGrid grid)
    {
        coordinate = coord;
        hexGrid = grid;
        UpdateVisual();
    }

    private void OnMouseDown()
    {
        ToggleOccupation();
    }

    public void ToggleOccupation()
    {
        isOccupied = !isOccupied;
        UpdateVisual();

        // Notify the grid about the change
        if (hexGrid != null)
        {
            hexGrid.OnTileChanged(this);
        }
    }

    public void SetOccupied(bool occupied)
    {
        isOccupied = occupied;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        // Destroy current visual if it exists
        if (currentVisual != null)
        {
            if (Application.isPlaying)
            {
                Destroy(currentVisual);
            }
            else
            {
                DestroyImmediate(currentVisual);
            }
        }

        // Create new visual based on occupation state
        GameObject prefabToUse = isOccupied ? occupiedPrefab : unoccupiedPrefab;

        if (prefabToUse != null)
        {
            currentVisual = Instantiate(prefabToUse, transform);
            currentVisual.transform.localPosition = Vector3.zero;
            currentVisual.transform.localRotation = Quaternion.identity;
        }
        else
        {
            Debug.LogWarning($"Missing prefab for hex tile at {coordinate}. Occupied: {isOccupied}");
        }
    }

    private void OnValidate()
    {
        // Update visual in editor when values change
        if (!Application.isPlaying)
        {
            UpdateVisual();
        }
    }

    // Helper method to get neighbors (useful for gameplay logic)
    public HexCoordinate[] GetNeighborCoordinates()
    {
        return new HexCoordinate[]
        {
            new HexCoordinate(coordinate.q + 1, coordinate.r),     // East
            new HexCoordinate(coordinate.q + 1, coordinate.r - 1), // Northeast
            new HexCoordinate(coordinate.q, coordinate.r - 1),     // Northwest
            new HexCoordinate(coordinate.q - 1, coordinate.r),     // West
            new HexCoordinate(coordinate.q - 1, coordinate.r + 1), // Southwest
            new HexCoordinate(coordinate.q, coordinate.r + 1)      // Southeast
        };
    }
}