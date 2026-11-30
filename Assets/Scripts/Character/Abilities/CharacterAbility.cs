using System.Collections;
using UnityEngine;

public abstract class CharacterAbility : MonoBehaviour
{
    protected Character Character => _character;

    private Character _character;

    protected virtual void Awake()
    {
        _character = GetComponentInParent<Character>();
    }

    public abstract bool ShouldTrigger(BattleEvent e);
    public abstract IEnumerator Trigger(BattleEvent e);
}
