using TMPro;
using UnityEngine;

public class CharacterPowerUI : MonoBehaviour
{
    private Character _character;
    private TMP_Text _label;

    public void ShowPower()
    {
        _label.text = _character.CurrentPower.ToString();
    }

    private void Awake()
    {
        _character = GetComponentInParent<Character>();
        _label = GetComponentInChildren<TMP_Text>();
    }
}