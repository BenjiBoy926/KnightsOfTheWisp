using UnityEngine;

public class PlayerMinimap : MonoBehaviour
{
    [SerializeField] private Color _attackColor = Color.red;
    [SerializeField] private Color _healColor = Color.green;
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

    private void Refresh()
    {
        bool isActive = _player.IsTargettingOtherCharacter();
        gameObject.SetActive(isActive);
        if (isActive)
        {
            transform.position = _player.CharacterAtCurrentCell.CurrentCellCenter;
            _pointer.SetColor(CalculateCorrectColor());
            _pointer.SetScale(_player.ActiveCharacter.IsRanged ? .5f : 1f);
        }
    }

    private Color CalculateCorrectColor()
    {
        return _player.ActiveCharacter.Faction == _player.CharacterAtCurrentCell.Faction ? _healColor : _attackColor;
    }
}