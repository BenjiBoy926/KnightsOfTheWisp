using UnityEngine;

public class CharacterAbility_Judgement : CharacterAbility
{
    [SerializeField] private int _potency = -1;

    public override bool ShouldActivate(BattleEvent e)
    {
        return e.Type == BattleEvent.EventType.AfterInteraction && e.IsAttack && e.Interactor.IsMyTurn;
    }

    public override void Activate(CharacterEventContext context)
    {
        context.TargetState.StackStatus<CharacterStatus_StrengthThisTurn>(_potency);
        context.TargetState.StackStatus<CharacterStatus_DefenseThisTurn>(_potency);
    }
}
