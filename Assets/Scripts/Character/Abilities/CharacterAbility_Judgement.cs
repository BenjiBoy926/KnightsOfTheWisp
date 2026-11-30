using System.Collections;
using UnityEngine;

public class CharacterAbility_Judgement : CharacterAbility
{
    [SerializeField] private int _strength = 1;

    public override bool ShouldTrigger(BattleEvent e)
    {
        return e.Type == BattleEvent.EventType.AfterInteraction && e.IsAttack && e.Interactor.IsMyTurn;
    }

    public override IEnumerator Trigger(BattleEvent e)
    {
        var strength = e.Target.AddStatus<CharacterStatus_StrengthThisTurn>();
        var defense = e.Target.AddStatus<CharacterStatus_DefenseThisTurn>();

        strength.Stack(-_strength);
        defense.Stack(-_strength);

        yield break;
    }
}
