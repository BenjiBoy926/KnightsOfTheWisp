using UnityEngine;

public class CharacterAbility_Judgement : CharacterAbility
{
    [SerializeField] private int _potency = -1;

    public override bool ShouldActivate(CharacterEventContext context)
    {
        return context.Event.Type == BattleEvent.EventType.AfterInteraction && context.Event.IsAttack && context.InteractorState.Character.IsMyTurn;
    }

    public override void Activate(CharacterEventContext context)
    {
        context.TargetState.StackStatus<CharacterStatus_StrengthThisTurn>(_potency);
        context.TargetState.StackStatus<CharacterStatus_DefenseThisTurn>(_potency);
    }
}
