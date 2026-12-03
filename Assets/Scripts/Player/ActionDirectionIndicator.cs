using UnityEngine;

public class ActionDirectionIndicator : MonoBehaviour
{
    [SerializeField] private Color _attackColor = Color.red;
    [SerializeField] private Color _healColor = Color.green;
    private SpriteRenderer _renderer;
    private Player _player;

    private void Awake()
    {
        _renderer = GetComponentInChildren<SpriteRenderer>();
        _player = GetComponentInParent<Player>();
        _renderer.enabled = false;
    }

    private void OnEnable()
    {
        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged += OnCharacterAtCurrentCellChanged;
        _player.PositionChanged += OnPlayerPositionChanged;
    }

    private void OnDisable()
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
            transform.up = toTarget;
        }
    }

    private void Refresh()
    {
        bool isActive = _player.IsTargettingOtherCharacter();
        _renderer.enabled = isActive;
        if (isActive)
        {
            transform.position = _player.CharacterAtCurrentCell.CurrentCellCenter;
            _renderer.color = CalculateCorrectColor();
        }
    }

    private Color CalculateCorrectColor()
    {
        return _player.ActiveCharacter.Faction == _player.CharacterAtCurrentCell.Faction ? _healColor : _attackColor;
    }
}