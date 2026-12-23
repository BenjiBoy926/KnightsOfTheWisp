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

    public abstract bool ShouldRespondTo(BattleEvent e);
    public abstract IEnumerator RespondTo(BattleEvent e);
}
