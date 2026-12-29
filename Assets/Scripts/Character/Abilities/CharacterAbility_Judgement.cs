using UnityEngine;

public class CharacterAbility_Judgement : CharacterAbility
{
    [SerializeField] private int _potency = -1;

    public override bool ShouldActivate(CharacterEventContext context)
    {
        return context.Type == BattleEvent.EventType.AfterInteraction && context.IsAttack && context.IsInteractorsTurn;
    }

    public override void Activate(CharacterEventContext context)
    {
        context.StackStatusOnTarget<CharacterStatus_StrengthThisTurn>(_potency);
        context.StackStatusOnTarget<CharacterStatus_DefenseThisTurn>(_potency);
    }
}
