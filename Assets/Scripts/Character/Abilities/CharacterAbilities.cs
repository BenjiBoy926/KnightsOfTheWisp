using System.Collections;
using UnityEngine;

public class CharacterAbilities : MonoBehaviour
{
    private CharacterAbility[] _abilities;

    private void Awake()
    {
        _abilities = GetComponents<CharacterAbility>();
    }

    public IEnumerator GetActivationSequence(BattleEvent e)
    {
        foreach (var ability in _abilities)
        {
            if (ability.ShouldTrigger(e))
            {
                yield return ability.Trigger(e);
            }
        }
    }
}
