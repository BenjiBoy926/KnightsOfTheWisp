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
        var strength = e.Target.AddStatus<CharacterStatus_StrengthThisTurn>();
        yield break;
    }
}
