using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerPreview : MonoBehaviour
{
    [SerializeField] private CharacterDetailPanel _interactorPanel;
    [SerializeField] private CharacterDetailPanel _targetPanel;
    private Player _player;

    private void Awake()
    {
        _player = GetComponent<Player>();
    }

    private void Start()
    {
        _targetPanel.HideImmediately();
        Refresh();
    }

    private void OnEnable()
    {
        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged += OnCharacterAtCurrentCellChanged;
    }

    private void OnDisable()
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
        if (ShouldBeEnabled())
        {
            Enable();
        }
        else
        {
            Disable();
        }
    }

    private bool ShouldBeEnabled()
    {
        return _player.ActiveCharacter;
    }

    private void Enable()
    {
        InteractionResult result = InteractionResult.Calculate(_player.ActiveCharacter, _player.CharacterAtCurrentCell);
        _interactorPanel.Preview(result.Interactor);
        if (_player.IsTargettingOtherCharacter())
        {
            _targetPanel.Populate(_player.CharacterAtCurrentCell);
            _targetPanel.Preview(result.Target);
            _targetPanel.Show();
        }
        else
        {
            _targetPanel.Hide();
        }
    }

    private void Disable()
    {
        _interactorPanel.ClearPreview();
        _targetPanel.Hide();
    }
}