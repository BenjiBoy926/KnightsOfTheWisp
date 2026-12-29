using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(SortingGroup))]
public class CharacterUI : MonoBehaviour
{
    [SerializeField, SortingLayer] private int _previewSortingLayer;
    [SerializeField] private float _showHideTweenDuration = .35f;

    private Character _character;
    private CharacterHealthUI _healthUI;
    private CharacterStrengthUI _strengthUI;
    private CharacterEnergyUI _energyUI;
    
    private SortingGroup _sortingGroup;
    private int _defaultSortingLayer;

    private void Awake()
    {
        _character = GetComponentInParent<Character>();
        _healthUI = GetComponentInChildren<CharacterHealthUI>();
        _strengthUI = GetComponentInChildren<CharacterStrengthUI>();
        _energyUI = GetComponentInChildren<CharacterEnergyUI>();

        _sortingGroup = GetComponent<SortingGroup>();
        _defaultSortingLayer = _sortingGroup.sortingLayerID;
    }

    public void Show()
    {
        transform.DOKill();
        transform.DOScaleX(1, _showHideTweenDuration);
    }

    public void Hide()
    {
        transform.DOKill();
        transform.DOScaleX(0, _showHideTweenDuration);
    }

    public void Preview(CharacterState state)
    {
        _healthUI.Preview(state);
        _energyUI.Preview(state);
        _sortingGroup.sortingLayerID = _previewSortingLayer;
    }

    public void ClearPreview()
    {
        _healthUI.ClearPreview();
        _energyUI.ClearPreview();
        _sortingGroup.sortingLayerID = _defaultSortingLayer;
    }

    public void ShowCurrentHealth()
    {
        _healthUI.ShowCurrentHealth();
    }

    public void AnimateCurrentEnergy()
    {
        _energyUI.AnimateCurrentEnergy();
    }

    public void ShowCurrentEnergy()
    {
        _energyUI.ShowCurrentEnergy();
    }

    public void ShowStrength()
    {
        if (_strengthUI)
        {
            _strengthUI.ShowStrength();
        }
    }

    public void ShakeHealthUI()
    {
        _healthUI.Shake();
    }
}