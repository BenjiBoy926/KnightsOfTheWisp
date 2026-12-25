using UnityEngine;

public class CharacterAbilities : MonoBehaviour
{
    private CharacterAbility[] _abilities;

    private void Awake()
    {
        _abilities = GetComponents<CharacterAbility>();
    }

    public void Activate(CharacterEventContext context)
    {
        foreach (var ability in _abilities)
        {
            if (ability.ShouldActivate(context.Event))
            {
                ability.Activate(context);
            }
        }
    }
}
