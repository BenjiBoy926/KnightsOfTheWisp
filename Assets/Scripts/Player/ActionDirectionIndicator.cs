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
        RefreshIsActive();
    }

    private void Update()
    {
        RefreshIsActive();
        if (_renderer.enabled)
        {
            // NOTE: update the POSITION here as well as rotation because character at current cell can change without active state also changing
            Vector2 toTarget = _player.CharacterAtCurrentCell.CurrentCellCenter - _player.ActiveCharacter.CurrentCellCenter;
            transform.up = toTarget;
        }
    }

    private void RefreshIsActive()
    {
        SetIsActive(_player.IsTargettingOtherCharacter());
    }

    private void SetIsActive(bool isActive)
    {
        if (_renderer.enabled == isActive)
            return;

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