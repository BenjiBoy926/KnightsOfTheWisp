using System.Collections;
using UnityEngine;

public class CharacterAbility_Judgement : CharacterAbility
{
    public override bool ShouldTrigger(BattleEvent e)
    {
        return e.Type == BattleEvent.EventType.AfterInteraction && e.IsAttack && e.Interactor.IsMyTurn;
    }

    public override IEnumerator Trigger(BattleEvent e)
    {
        Debug.Log($"{e.Interactor} judges {e.Target}!", e.Interactor);
        yield break;
    }
}
