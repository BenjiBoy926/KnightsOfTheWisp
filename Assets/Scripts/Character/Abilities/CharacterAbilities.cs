using System.Collections;
using UnityEngine;

public class CharacterAbilities : MonoBehaviour
{
    private CharacterAbility[] _abilities;

    private void Awake()
    {
        _abilities = GetComponents<CharacterAbility>();
    }

    public bool ShouldRespondTo(BattleEvent e)
    {
        foreach (var ability in _abilities)
        {
            if (ability.ShouldRespondTo(e))
            {
                return true;
            }
        }
        return false;
    }

    public IEnumerator RespondTo(BattleEvent e)
    {
        foreach (var ability in _abilities)
        {
            if (ability.ShouldRespondTo(e))
            {
                yield return ability.RespondTo(e);
            }
        }
    }
}
