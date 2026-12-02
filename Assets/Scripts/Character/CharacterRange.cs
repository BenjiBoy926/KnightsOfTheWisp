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

    [SerializeField] private List<TileBase> _wallTiles = new();
    private Character _character;
    private CharacterRangeDisplay _display;
    private HashSet<TileBase> _wallTilesSet;
    private readonly HashSet<Vector2Int> _traversibleCells = new();
    private readonly HashSet<Vector2Int> _stayableCells = new();
    private readonly HashSet<Vector2Int> _reachableCells = new();
    private readonly HashSet<Vector2Int> _allCells = new();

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
        _traversibleCells.Clear();
        _traversibleCells.UnionWith(result.VisitedCells);

        _stayableCells.Clear();
        foreach (var traversibleCell in _traversibleCells)
        {
            if (_character.CouldStayInCell(traversibleCell))
            {
                _stayableCells.Add(traversibleCell);
            }
        }

        _reachableCells.Clear();
        if (_character.IsRanged)
        {
            SetRangedReachableCells();
        }
        else
        {
            SetMeleeReachableCells();
        }

        _allCells.Clear();
        _allCells.UnionWith(_traversibleCells);
        _allCells.UnionWith(_reachableCells);
    }

    private void SetMeleeReachableCells()
    {
        foreach (var cell in _stayableCells)
        {
            CellNeighbors neighbors = CellNeighbors.Get(cell);
            for (int i = 0; i < CellNeighbors.Count; i++)
            {
                Vector2Int neighbor = neighbors[i];
                _reachableCells.Add(neighbor);
            }
        }
    }

    private void SetRangedReachableCells()
    {
        foreach (var stayableCell in _stayableCells)
        {            
            for (int x = -2; x <= 2; x++)
            {
                for (int y = -2; y <= 2; y++)
                {
                    if (Mathf.Abs(x) + Mathf.Abs(y) == 2)
                    {
                        Vector2Int cell = stayableCell + new Vector2Int(x, y);
                        _reachableCells.Add(cell);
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

    public Vector2 ClampToStayableCells(Vector2 position)
    {
        return ClampToCells(position, _stayableCells);
    }

    public Vector2 ClampToReachableCells(Vector2 position)
    {
        return ClampToCells(position, _reachableCells);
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

    private Vector2 ClampToCells(Vector2 position, HashSet<Vector2Int> cells)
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
        int targetDistance = _character.IsRanged && other.Faction != _character.Faction ? 2 : 1;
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
