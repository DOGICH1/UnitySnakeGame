using UnityEngine;

public class GridController : MonoBehaviour
{
    [SerializeField] private Grid grid;

    public Vector3Int GetGridCoordinates(Vector2 position)
    {
        return grid.WorldToCell(position);
    }

    public Vector3 GetWorldPosition(Vector3Int gridCoordinates)
    {
        return grid.CellToWorld(gridCoordinates);
    }

}
