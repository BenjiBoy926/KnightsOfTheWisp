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
    [SerializeField] private float _interactionStayableAlpha = 1;
    private Player _player;
    private Character _targetCharacter;
    private readonly Dictionary<Vector2Int, SpriteRenderer> _cells = new();
    private Mode _currentMode = Mode.None;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();
    }

    private void OnEnable()
    {
        _player.HoveredCharacterChanged += OnHoveredCharacterChanged;
        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged += OnCharacterAtCurrentCellChanged;
    }

    private void OnDisable()
    {
        _player.HoveredCharacterChanged -= OnHoveredCharacterChanged;
        _player.ActiveCharacterChanged -= OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged -= OnCharacterAtCurrentCellChanged;
    }

    private void OnHoveredCharacterChanged()
    {
        Refresh();
    }

    private void OnActiveCharacterChanged()
    {
        Refresh();
    }

    private void OnCharacterAtCurrentCellChanged()
    {
        Refresh();
    }

    private void Refresh()
    {
        _currentMode = CalculateTargetMode();
        SetTargetCharacter(CalculateTargetCharacter());
        RefreshAppearance();
    }

    private Character CalculateTargetCharacter()
    {
        return _player.HoveredCharacter ? _player.HoveredCharacter : _player.ActiveCharacter;
    }

    private void SetTargetCharacter(Character character)
    {
        if (_targetCharacter == character)
            return;

        _targetCharacter = character;
        Clear();
        AddAllCells();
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

    private void RefreshAppearance()
    {
        switch (_currentMode)
        {
            case Mode.None:
                Clear();
                break;
            case Mode.Transparent:
                SetAlphaOfAllCells(_transparentAlpha);
                break;
            case Mode.Opaque:
                SetAlphaOfAllCells(_opaqueAlpha);
                break;
            case Mode.Preview:
                SetAlphaOfAllCells(_previewAlpha);
                SetAlphaOfCells(_player.InteractionStayableCells, _interactionStayableAlpha);
                break;
        }
    }

    private void Clear()
    {
        foreach (var cellHighlight in _cells.Values)
        {
            Destroy(cellHighlight.gameObject);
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
        SpriteRenderer cellHighlight = Instantiate(_cellPrefab, position, Quaternion.identity, transform);
        cellHighlight.color = GetCellColor(cell);
        _cells.Add(cell, cellHighlight);
        return cellHighlight;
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

    private void SetAlphaOfAllCells(float alpha)
    {
        foreach (var cellHighlight in _cells.Values)
        {
            cellHighlight.color = cellHighlight.color.SetAlpha(alpha);
        }
    }

    private void SetAlphaOfCells(HashSet<Vector2Int> cells, float alpha)
    {
        foreach (var cell in cells)
        {
            if (_cells.TryGetValue(cell, out var cellHighlight))
            {
                cellHighlight.color = cellHighlight.color.SetAlpha(alpha);
            }
        }
    }
}
