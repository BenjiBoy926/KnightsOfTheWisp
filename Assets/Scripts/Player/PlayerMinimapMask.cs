using System.Collections.Generic;
using UnityEngine;

public class PlayerMinimapMask : MonoBehaviour
{
    [SerializeField] private PlayerMinimapPointer _maskPrefab;
    private Player _player;
    private readonly List<PlayerMinimapPointer> _masks = new();
    private readonly HashSet<Vector2Int> _allPossibleInteractionStayableCells = new();

    private void Awake()
    {
        _player = GetComponentInParent<Player>();
        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged += OnCharacterAtCurrentCellChanged;
    }

    private void OnDestroy()
    {
        _player.ActiveCharacterChanged -= OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged -= OnCharacterAtCurrentCellChanged;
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
        Clear();
        if (_player.IsTargettingOtherCharacter())
        {
            AddMasks();
        }
    }

    private void Clear()
    {
        foreach (var mask in _masks)
        {
            Destroy(mask.gameObject);
        }
        _masks.Clear();
    }

    private void AddMasks()
    {
        Character interactor = _player.ActiveCharacter;
        Character target = _player.CharacterAtCurrentCell;

        _allPossibleInteractionStayableCells.Clear();
        CharacterRange.Expand(target.CurrentCell, interactor.InteractionRange, _allPossibleInteractionStayableCells);

        foreach (var cell in _allPossibleInteractionStayableCells)
        {
            if (!_player.InteractionStayableCells.Contains(cell))
            {
                AddMask(cell);
            }
        }
    }

    private void AddMask(Vector2Int cell)
    {
        PlayerMinimapPointer mask = Instantiate(_maskPrefab, transform);
        Vector2 stayPosition = _player.CellToWorld(cell);
        mask.SetDirection(_player.CharacterAtCurrentCell.CurrentCellCenter - stayPosition);
        mask.SetScale(_player.ActiveCharacter);
        mask.gameObject.SetActive(true);
        _masks.Add(mask);
    }
}