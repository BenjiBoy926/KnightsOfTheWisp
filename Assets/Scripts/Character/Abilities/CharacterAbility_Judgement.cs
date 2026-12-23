using System.Collections;
using UnityEngine;

public class CharacterAbility_Judgement : CharacterAbility
{
    [SerializeField] private int _potency = -1;

    public override bool ShouldRespondTo(BattleEvent e)
    {
        return e.Type == BattleEvent.EventType.AfterInteraction && e.IsAttack && e.Interactor.IsMyTurn;
    }

    public override IEnumerator RespondTo(BattleEvent e)
    {
        e.Target.StackStatus<CharacterStatus_StrengthThisTurn>(_potency);
        e.Target.StackStatus<CharacterStatus_DefenseThisTurn>(_potency);
        yield break;
    }
}
