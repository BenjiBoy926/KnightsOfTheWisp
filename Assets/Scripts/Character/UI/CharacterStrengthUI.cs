using TMPro;
using UnityEngine;

public class CharacterStrengthUI : MonoBehaviour
{
    private Character _character;
    private TMP_Text _label;

    public void ShowStrength()
    {
        _label.text = _character.CurrentStrength.ToString();
    }

    private void Awake()
    {
        _character = GetComponentInParent<Character>();
        _label = GetComponentInChildren<TMP_Text>();
    }
}