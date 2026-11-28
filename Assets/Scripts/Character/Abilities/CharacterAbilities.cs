using System.Collections;
using UnityEngine;

public class CharacterAbilities : MonoBehaviour
{
    private Character _character;

    private void Awake()
    {
        _character = GetComponentInParent<Character>();
    }

    public IEnumerator GetActivationSequence(BattleEvent e)
    {
        Debug.Log($"Abilities activated. Event: {e}", _character);
        yield break;
    }
}
