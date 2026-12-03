using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CharacterRangeDisplay : MonoBehaviour
{
    private enum Mode
    {
        None, Transparent, Opaque, Preview
    }

    private Character Character => _player.HoveredCharacter ? _player.HoveredCharacter : _player.ActiveCharacter;

    [SerializeField] private SpriteRenderer _cellPrefab;
    [SerializeField] private Color _stayableCellColor = Color.blue;
    [SerializeField] private Color _attackableCellColor = Color.red;
    [SerializeField] private Color _allyInteractionCellColor = Color.green;
    [SerializeField] private float _transparentAlpha = 0.2f;
    [SerializeField] private float _opaqueAlpha = 0.5f;
    [FormerlySerializedAs("_nearInvisibleAlpha")]
    [SerializeField] private float _previewAlpha = 0.05f;
    private Player _player;
    private readonly HashSet<SpriteRenderer> _cells = new();
    private Mode _currentMode = Mode.None;
    private float _currentAlpha = 0;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();
    }

    private void Update()
    {
        SetCurrentMode(CalculateTargetMode());
    }

    private Mode CalculateTargetMode()
    {
        if (_player.IsTargettingOtherCharacter())
        {
            return Mode.Preview;
        }
        else if (_player.ActiveCharacter)
        {
            return Mode.Opaque;
        }
        else if (_player.HoveredCharacter)
        {
            return Mode.Transparent;
        }
        return Mode.None;
    }

    private void SetCurrentMode(Mode mode)
    {
        if (_currentMode == mode) 
            return;
        
        if (mode == Mode.None)
        {
            Clear();
        }
        else if (_currentMode == Mode.None)
        {
            AddAllCells();
        }

        _currentMode = mode;
        switch (mode)
        {
            case Mode.None:
                Clear();
                break;
            case Mode.Transparent:
                SetCurrentAlpha(_transparentAlpha);
                break;
            case Mode.Opaque:
                SetCurrentAlpha(_opaqueAlpha);
                break;
            case Mode.Preview:
                SetCurrentAlpha(_previewAlpha);
                break;
        }
    }

    private void Clear()
    {
        foreach (var cell in _cells)
        {
            Destroy(cell.gameObject);
        }
        _cells.Clear();
    }

    private void AddAllCells()
    {
        if (!Character)
            return;

        foreach (var cell in Character.AllCellsInRange)
        {
            AddCell(cell);
        }
    }

    private SpriteRenderer AddCell(Vector2Int cell)
    {
        Vector2 position = Character.CellToWorld(cell);
        SpriteRenderer cellObj = Instantiate(_cellPrefab, position, Quaternion.identity, transform);
        cellObj.color = GetCellColor(cell);
        _cells.Add(cellObj);
        return cellObj;
    }

    private Color GetCellColor(Vector2Int cell)
    {
        if (Character.IsAllyInCell(cell))
        {
            return _allyInteractionCellColor;
        }
        else if (Character.IsStayable(cell))
        {
            return _stayableCellColor;
        }
        else
        {
            return _attackableCellColor;
        }
    }

    private void SetCurrentAlpha(float alpha)
    {
        _currentAlpha = alpha;
        ReflectCurrentAlpha();
    }

    private void ReflectCurrentAlpha()
    {
        foreach (var cell in _cells)
        {
            Color color = cell.color;
            color.a = _currentAlpha;
            cell.color = color;
        }
    }
}
