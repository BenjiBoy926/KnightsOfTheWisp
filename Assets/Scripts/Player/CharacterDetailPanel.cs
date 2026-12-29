using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class CharacterDetailPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameLabel;
    [SerializeField] private Image _iconImage;
    [SerializeField] private Image _healthImage;
    [SerializeField] private TMP_Text _healthLabel;
    [SerializeField] private Image _strengthImage;
    [SerializeField] private TMP_Text _strengthLabel;
    [SerializeField] private TMP_Text _energyLabel;

    [Space]
    [SerializeField] private float _previewFadeDuration = .35f;
    [SerializeField] private float _shownXPosition = -10;
    [SerializeField] private float _hiddenXPosition = -130;
    [SerializeField] private float _hideShowDuration = .35f;

    private RectTransform _rectTransform;
    private GameObject _allElements;
    private Character _target;

    private void Awake()
    {
        _rectTransform = transform as RectTransform;
        _allElements = transform.GetChild(0).gameObject;
    }

    public void HideImmediately()
    {
        transform.DOKill();
        Vector2 position = _rectTransform.anchoredPosition;
        position.x = _hiddenXPosition;
        _rectTransform.anchoredPosition = position;
    }

    public void Show()
    {
        _rectTransform.DOKill();
        _rectTransform.DOAnchorPosX(_shownXPosition, _hideShowDuration);
    }

    public void Hide()
    {
        _rectTransform.DOKill();
        _rectTransform.DOAnchorPosX(_hiddenXPosition, _hideShowDuration);
    }

    public void Populate(Character character)
    {
        SetTarget(character);
    }

    public void Preview(CharacterState state)
    {
        ClearPreview();

        ShowHealth(state.Health);
        ShowStrength(state.Strength);
        ShowEnergy(state.Energy);

        if (state.Health != _target.CurrentHealth)
        {
            PlayLabelPreviewFlash(_healthLabel);
        }
        if (state.Strength != _target.CurrentStrength)
        {
            PlayLabelPreviewFlash(_strengthLabel);
        }
        if (state.Energy != _target.CurrentEnergy)
        {
            PlayLabelPreviewFlash(_energyLabel);
        }
    }

    private void PlayLabelPreviewFlash(TMP_Text label)
    {
        label.DOKill();
        label.color = label.color.SetAlpha(1);
        label.DOFade(0, _previewFadeDuration).SetLoops(-1, LoopType.Yoyo);
    }

    public void ClearPreview()
    {
        Refresh();
    }

    private void SetTarget(Character target)
    {
        _target = target;
        Refresh();
    }

    private void Refresh()
    {
        _healthLabel.DOKill();
        _strengthLabel.DOKill();
        _energyLabel.DOKill();
        _allElements.SetActive(_target);

        if (_target)
        {
            _nameLabel.text = _target.Name;
            _iconImage.sprite = _target.Icon;

            ShowHealth(_target.CurrentHealth);
            ShowStrength(_target.CurrentStrength);
            ShowEnergy(_target.CurrentEnergy);
        }
        else
        {
            _nameLabel.text = string.Empty;
        }
    }

    private void ShowStrength(int strength)
    {
        _strengthImage.sprite = _target.GetStrengthIcon();
        _strengthLabel.text = strength.ToString();
        _strengthLabel.color = _target.GetStrengthColor(strength);
    }

    private void ShowHealth(int health)
    {
        _healthImage.sprite = _target.GetHeartSprite(health);
        _healthLabel.text = health.ToString();
        _healthLabel.color = _target.GetHealthColor(health);
    }

    private void ShowEnergy(int energy)
    {
        _energyLabel.text = energy.ToString();
        _energyLabel.color = _target.GetEnergyColor(energy);
    }
}