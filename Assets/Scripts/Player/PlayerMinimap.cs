using UnityEngine;

public class ActionDirectionIndicator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _colorTick;
    [SerializeField] private Color _attackColor = Color.red;
    [SerializeField] private Color _healColor = Color.green;
    private Player _player;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();

        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged += OnCharacterAtCurrentCellChanged;
        _player.PositionChanged += OnPlayerPositionChanged;

        gameObject.SetActive(false);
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
            transform.up = toTarget;
        }
    }

    private void Refresh()
    {
        bool isActive = _player.IsTargettingOtherCharacter();
        gameObject.SetActive(isActive);
        if (isActive)
        {
            transform.position = _player.CharacterAtCurrentCell.CurrentCellCenter;
            _colorTick.color = CalculateCorrectColor();
        }
    }

    private Color CalculateCorrectColor()
    {
        return _player.ActiveCharacter.Faction == _player.CharacterAtCurrentCell.Faction ? _healColor : _attackColor;
    }
}