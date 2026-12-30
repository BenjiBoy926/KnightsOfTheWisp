using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerDetailPanels : MonoBehaviour
{
    [SerializeField] private CharacterDetailPanel _primaryPanel;
    [SerializeField] private CharacterDetailPanel _secondaryPanel;
    private Player _player;

    private void Awake()
    {
        _player = GetComponent<Player>();
    }

    private void Start()
    {
        _primaryPanel.HideImmediately();
        _secondaryPanel.HideImmediately();
    }

    private void OnEnable()
    {
        _player.HoveredCharacterChanged += OnHoveredCharacterChanged;
        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged += OnCharacterAtCurrentCellChanged;
        _player.IsInputAllowedChanged += OnInputAllowedChanged;
    }

    private void OnDisable()
    {
        _player.HoveredCharacterChanged -= OnHoveredCharacterChanged;
        _player.ActiveCharacterChanged -= OnActiveCharacterChanged;
        _player.CharacterAtCurrentCellChanged -= OnCharacterAtCurrentCellChanged;
        _player.IsInputAllowedChanged -= OnInputAllowedChanged;
    }

    private void OnHoveredCharacterChanged()
    {
        PopulatePrimaryPanel(_player.HoveredCharacter);
    }

    private void OnActiveCharacterChanged()
    {
        PopulatePrimaryPanel(_player.ActiveCharacter);
        RefreshPreview();
    }

    private void OnCharacterAtCurrentCellChanged()
    {
        RefreshPreview();
    }

    private void OnInputAllowedChanged()
    {
        if (!_player.IsInputAllowed)
        {
            _primaryPanel.Hide();
            _secondaryPanel.Hide();
        }
    }

    private void PopulatePrimaryPanel(Character character)
    {
        if (character)
        {
            _primaryPanel.Show();
            _primaryPanel.Populate(character);
        }
    }

    private void RefreshPreview()
    {
        if (ShouldPreviewBeEnabled())
        {
            EnablePreview();
        }
        else
        {
            DisablePreview();
        }
    }

    private bool ShouldPreviewBeEnabled()
    {
        return _player.ActiveCharacter;
    }

    private void EnablePreview()
    {
        InteractionResult result = InteractionResult.Calculate(_player.ActiveCharacter, _player.CharacterAtCurrentCell);
        _primaryPanel.Preview(result.Interactor);
        if (_player.IsTargettingOtherCharacter())
        {
            _secondaryPanel.Populate(_player.CharacterAtCurrentCell);
            _secondaryPanel.Preview(result.Target);
            _secondaryPanel.Show();
            _player.ActiveCharacter.PreviewInteraction(_player.CharacterAtCurrentCell);
        }
        else
        {
            _secondaryPanel.Hide();
            _player.ActiveCharacter.ClearInteractionPreview();
        }
    }

    private void DisablePreview()
    {
        _primaryPanel.ClearPreview();
        _secondaryPanel.Hide();
    }
}