using UnityEngine;

public class CharacterAbilities : MonoBehaviour
{
    private CharacterAbility[] _abilities;

    private void Awake()
    {
        _abilities = GetComponents<CharacterAbility>();
    }

    public void Activate(BattleEvent e, ref CharacterInfo interactor, ref CharacterInfo target)
    {
        foreach (var ability in _abilities)
        {
            if (ability.ShouldActivate(e))
            {
                ability.Activate(e, ref interactor, ref target);
            }
        }
    }
}
