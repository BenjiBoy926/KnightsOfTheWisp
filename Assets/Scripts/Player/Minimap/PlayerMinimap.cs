using UnityEngine;

public class PlayerMinimap : MonoBehaviour
{
    public float SizePercent => transform.localScale.x;
    public Vector2 Size => _player.CellSize * SizePercent;
    public Rect Rect
    {
        get
        {
            Rect rect = default;
            rect.size = Size;
            rect.center = transform.position;
            return rect;
        }
    }

    [SerializeField] private float _meleeSizePercent = 1.5f;
    [SerializeField] private float _rangedSizePercent = 2f;
    private PlayerMinimapPointer _pointer;
    private Player _player;

    private void Awake()
    {
        _pointer = GetComponentInChildren<PlayerMinimapPointer>(true);
        _player = GetComponentInParent<Player>();

        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged += OnCharacterAtCurrentCellChanged;
        _player.PositionChanged += OnPlayerPositionChanged;
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDestroy()
    {
        _player.ActiveCharacterChanged -= OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged -= OnCharacterAtCurrentCellChanged;
        _player.PositionChanged -= OnPlayerPositionChanged;
    }

    private void OnActiveCharacterChanged()
    {
        Refresh();
    }

    private void OnCharacterAtCurrentCellChanged()
    {
        Refresh();
    }

    private void OnPlayerPositionChanged()
    {
        if (_player.IsTargettingOtherCharacter())
        {
            Vector2 toTarget = _player.CharacterAtCurrentCell.CurrentCellCenter - _player.ActiveCharacter.CurrentCellCenter;
            _pointer.SetDirection(toTarget);
        }
    }

    public bool Contains(Vector2 position)
    {
        return Rect.Contains(position);
    }

    public Vector2Int SelectInteractionStayableCell(Vector2 position)
    {
        Vector2 targetCellCenter = _player.CharacterAtCurrentCell.CurrentCellCenter;
        Vector2 cursorToTarget = targetCellCenter - position;

        Vector2Int closestCell = _player.ActiveCharacter.CurrentCell;
        float smallestAngle = float.MaxValue;

        foreach (var cell in _player.InteractionStayableCells)
        {
            Vector2 cellToTarget = targetCellCenter - _player.CellToWorld(cell);
            float angle = Vector2.Angle(cursorToTarget, cellToTarget);
            if (angle < smallestAngle)
            {
                smallestAngle = angle;
                closestCell = cell;
            }
        }
        return closestCell;
    }

    private void Refresh()
    {
        bool isActive = _player.IsTargettingOtherCharacter();
        gameObject.SetActive(isActive);
        if (isActive)
        {
            transform.position = _player.CharacterAtCurrentCell.CurrentCellCenter;
            transform.localScale = Vector3.one * (_player.ActiveCharacter.IsRanged ? _rangedSizePercent : _meleeSizePercent);
        }
    }
}