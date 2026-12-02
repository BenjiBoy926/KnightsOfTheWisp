using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Character))]
[RequireComponent(typeof(CharacterRangeDisplay))]
public class CharacterRange : MonoBehaviour
{
    private const float ClampMargin = 1e-3f;

    public HashSet<Vector2Int> AllCells => _allCells;
    public HashSet<Vector2Int> StayableCells => _stayableCells;
    public HashSet<Vector2Int> SelectableCells => _selectableCells;

    [SerializeField] private List<TileBase> _wallTiles = new();
    private Character _character;
    private CharacterRangeDisplay _display;
    private HashSet<TileBase> _wallTilesSet;
    private readonly HashSet<Vector2Int> _stayableCells = new();
    private readonly HashSet<Vector2Int> _reachableCells = new();
    private readonly HashSet<Vector2Int> _allCells = new();
    private readonly HashSet<Vector2Int> _selectableCells = new();

    private void Awake()
    {
        _character = GetComponent<Character>();
        _display = GetComponent<CharacterRangeDisplay>();
        _wallTilesSet = new(_wallTiles);
    }

    // TODO: this method has become very expensive, need to reduce GC alloc here and in SearchGrid
    public void Refresh()
    {
        GridSearchResult result = _character.SearchGrid(new GridSearchStrategy.FindAllCellsInRange());

        _stayableCells.Clear();
        foreach (var traversibleCell in result.VisitedCells)
        {
            if (_character.CouldStayInCell(traversibleCell))
            {
                _stayableCells.Add(traversibleCell);
            }
        }

        _reachableCells.Clear();
        if (_character.IsRanged)
        {
            Expand(_stayableCells, _reachableCells, 2);
        }
        else
        {
            Expand(_stayableCells, _reachableCells, 1);
        }

        _allCells.Clear();
        _allCells.UnionWith(result.VisitedCells);
        _allCells.UnionWith(_reachableCells);

        _selectableCells.Clear();
        _selectableCells.UnionWith(_allCells);
        // To cover special case where ranged character has holes that the player cursor needs to be able to move through
        if (_character.IsRanged)
        {
            Expand(_stayableCells, _selectableCells, 1);
        }
    }

    private static void Expand(HashSet<Vector2Int> source, HashSet<Vector2Int> destination, int range)
    {
        foreach (var sourceCell in source)
        {
            for (int x = -range; x <= range; x++)
            {
                for (int y = -range; y <= range; y++)
                {
                    if (Mathf.Abs(x) + Mathf.Abs(y) == range)
                    {
                        Vector2Int cell = sourceCell + new Vector2Int(x, y);
                        destination.Add(cell);
                    }
                }
            }
        }
    }

    public void ShowTransparentRange()
    {
        _display.ShowTransparent();
    }

    public void ShowOpaqueRange()
    {
        _display.ShowOpaque();
    }

    public void ShowNearInvisibleRange()
    {
        _display.ShowNearInvisible();
    }

    public void Hide()
    {
        _display.Hide();
    }

    public bool CouldWalkThroughCell(Vector2Int cell)
    {
        TileBase tile = _character.GetTile(cell);
        return tile && !_wallTilesSet.Contains(tile) && !_character.IsEnemyInCell(cell, out _);
    }

    public bool Contains(Vector2Int cell)
    {
        return _allCells.Contains(cell);
    }

    public bool IsReachable(Vector2Int cell)
    {
        return _reachableCells.Contains(cell);
    }

    public bool IsStayable(Vector2Int cell)
    {
        return _stayableCells.Contains(cell);
    }

    public Vector2 ClampToCells(Vector2 position, HashSet<Vector2Int> cells)
    {
        Vector2Int currentCell = _character.WorldToCell(position);
        if (cells.Contains(currentCell)) return position;

        // NOTE: min rect distance is 1 but should be higher for characters with a wider attack range
        Vector2Int closestCell = ClosestCell(position, cells);
        Vector2 cellPosition = _character.CellToWorld(closestCell);

        float xExtent = _character.CellWidth / 2 - (ClampMargin * 2);
        float yExtent = _character.CellHeight / 2 - (ClampMargin * 2);
        Rect range = Rect.MinMaxRect(cellPosition.x - xExtent, cellPosition.y - yExtent, cellPosition.x + xExtent, cellPosition.y + yExtent);

        float x = Mathf.Clamp(position.x, range.xMin, range.xMax);
        float y = Mathf.Clamp(position.y, range.yMin, range.yMax);

        return new(x, y);
    }

    public Vector2Int ClosestCell(Vector2 input, HashSet<Vector2Int> cells)
    {
        Vector2Int inputCell = _character.WorldToCell(input);
        if (cells.Count == 0) return inputCell;

        Vector2Int closestCell = Vector2Int.zero;
        int closestRectangularDistance = int.MaxValue;
        float closestEuclidianDistance = float.MaxValue;
        foreach (Vector2Int cell in cells)
        {
            int rectangularDistance = RectangularDistance(inputCell, cell);
            float euclidianDistance = SqrDistance(input, cell);

            if (rectangularDistance < closestRectangularDistance ||
                (rectangularDistance == closestRectangularDistance && euclidianDistance < closestEuclidianDistance))
            {
                closestCell = cell;
                closestRectangularDistance = rectangularDistance;
                closestEuclidianDistance = euclidianDistance;
            }
        }
        return closestCell;
    }

    public void GetInteractionStayableCells(Character other, HashSet<Vector2Int> result)
    {
        // NOTE: this means that ranged characters attack AND heal from a distance.
        // From a gameplay standpoint it feels like a they should heal up close and only be able to attack far away.
        // But from a code standpoint it would be harder to implement.
        // So we will leave this in for now unless we become convinced that ranged characters really should heal up close.
        int targetDistance = _character.IsRanged ? 2 : 1;
        Vector2Int targetCell = other.CurrentCell;

        result.Clear();
        foreach (var cell in _stayableCells)
        {
            int distance = RectangularDistance(cell, targetCell);
            if (distance == targetDistance)
            {
                result.Add(cell);
            }
        }
    }

    private float SqrDistance(Vector2 position, Vector2Int cell)
    {
        Vector2 cellPosition = _character.CellToWorld(cell);
        return (position - cellPosition).sqrMagnitude;
    }

    public static int RectangularDistance(Vector2Int a, Vector2Int b)
    {
        int xDist = Mathf.Abs(a.x - b.x);
        int yDist = Mathf.Abs(a.y - b.y);
        return xDist + yDist;
    }
}
