using UnityEngine;

public abstract class CharacterAbility : MonoBehaviour
{
    public abstract bool ShouldActivate(BattleEvent e);
    public abstract void Activate(CharacterEventContext context);
}
