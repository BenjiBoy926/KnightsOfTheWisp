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

    [SerializeField] private Color _attackColor = Color.red;
    [SerializeField] private Color _healColor = Color.green;
    private PlayerMinimapPointer _pointer;
    private Player _player;
    private SpriteRenderer[] _renderers;

    private void Awake()
    {
        _pointer = GetComponentInChildren<PlayerMinimapPointer>(true);
        _player = GetComponentInParent<Player>();
        _renderers = GetComponentsInChildren<SpriteRenderer>(true);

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
        bool contains = Rect.Contains(position);
        Debug.Log($"{Rect.xMin}, {Rect.yMin} to {Rect.xMax}, {Rect.yMax} contains {position} = {contains}");
        return contains;
    }

    private void Refresh()
    {
        bool isActive = _player.IsTargettingOtherCharacter();
        gameObject.SetActive(isActive);
        if (isActive)
        {
            transform.position = _player.CharacterAtCurrentCell.CurrentCellCenter;
            RefreshColor();
            _pointer.SetScale(_player.ActiveCharacter.IsRanged ? .5f : 1f);
        }
    }

    private void RefreshColor()
    {
        foreach (var renderer in _renderers)
        {
            renderer.color = CalculateCorrectColor();
        }
    }

    private Color CalculateCorrectColor()
    {
        return _player.ActiveCharacter.Faction == _player.CharacterAtCurrentCell.Faction ? _healColor : _attackColor;
    }
}