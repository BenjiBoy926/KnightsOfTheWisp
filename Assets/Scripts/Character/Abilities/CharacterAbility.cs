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

    public abstract bool ShouldActivate(BattleEvent e);
    public abstract void Activate(BattleEvent e);
}
