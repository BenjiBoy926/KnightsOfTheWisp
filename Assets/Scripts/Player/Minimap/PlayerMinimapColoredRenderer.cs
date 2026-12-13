using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerMinimapColoredRenderer : MonoBehaviour
{
    [SerializeField] private Color _attackColor = Color.red;
    [SerializeField] private Color _healColor = Color.green;
    private SpriteRenderer _renderer;
    private Player _player;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _player = GetComponentInParent<Player>();

        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged += OnCharacterAtCurrentCellChanged;
        Refresh();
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
        if (_player.IsTargettingOtherCharacter())
        {
            _renderer.color = CalculateColor();
        }
    }

    private Color CalculateColor()
    {
        return _player.ActiveCharacter.Faction == _player.CharacterAtCurrentCell.Faction ? _healColor : _attackColor;
    }
}