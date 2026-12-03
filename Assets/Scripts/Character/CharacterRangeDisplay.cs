using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CharacterRangeDisplay : MonoBehaviour
{
    private enum Mode
    {
        None, Transparent, Opaque, Preview
    }

    [SerializeField] private SpriteRenderer _cellPrefab;
    [SerializeField] private Color _stayableCellColor = Color.blue;
    [SerializeField] private Color _attackableCellColor = Color.red;
    [SerializeField] private Color _allyInteractionCellColor = Color.green;
    [SerializeField] private float _transparentAlpha = 0.2f;
    [SerializeField] private float _opaqueAlpha = 0.5f;
    [FormerlySerializedAs("_nearInvisibleAlpha")]
    [SerializeField] private float _previewAlpha = 0.05f;
    private Player _player;
    private Character _targetCharacter;
    private readonly HashSet<SpriteRenderer> _cells = new();
    private Mode _currentMode = Mode.None;
    private float _currentAlpha = 0;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();
    }

    private void Update()
    {
        bool didCharacterChange = SetTargetCharacter(CalculateTargetCharacter());
        bool didModeChange = SetCurrentMode(CalculateTargetMode());
        if (didCharacterChange || didModeChange)
        {
            RefreshAppearance();
        }
    }

    private Character CalculateTargetCharacter()
    {
        return _player.HoveredCharacter ? _player.HoveredCharacter : _player.ActiveCharacter;
    }

    private bool SetTargetCharacter(Character character)
    {
        if (_targetCharacter == character)
            return false;

        _targetCharacter = character;
        Clear();
        AddAllCells();
        return true;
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

    private bool SetCurrentMode(Mode mode)
    {
        if (_currentMode == mode)
            return false;

        _currentMode = mode;
        RefreshAppearance();
        return true;
    }

    private void RefreshAppearance()
    {
        switch (_currentMode)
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
        if (!_targetCharacter)
            return;

        foreach (var cell in _targetCharacter.AllCellsInRange)
        {
            AddCell(cell);
        }
    }

    private SpriteRenderer AddCell(Vector2Int cell)
    {
        Vector2 position = _targetCharacter.CellToWorld(cell);
        SpriteRenderer cellObj = Instantiate(_cellPrefab, position, Quaternion.identity, transform);
        cellObj.color = GetCellColor(cell);
        _cells.Add(cellObj);
        return cellObj;
    }

    private Color GetCellColor(Vector2Int cell)
    {
        if (_targetCharacter.IsAllyInCell(cell))
        {
            return _allyInteractionCellColor;
        }
        else if (_targetCharacter.IsStayable(cell))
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
