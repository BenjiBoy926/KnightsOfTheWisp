using UnityEngine;

public abstract class CharacterAbility : MonoBehaviour
{
    public abstract bool ShouldActivate(BattleEvent e);
    public abstract void Activate(BattleEvent e, ref CharacterInfo interactor, ref CharacterInfo target);
}
