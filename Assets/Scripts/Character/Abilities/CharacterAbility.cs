using UnityEngine;

public abstract class CharacterAbility : MonoBehaviour
{
    public abstract bool ShouldActivate(CharacterEventContext context);
    public abstract void Activate(CharacterEventContext context);
}
