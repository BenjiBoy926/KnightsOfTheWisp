using UnityEngine;

public class CharacterAbility_Judgement : CharacterAbility
{
    [SerializeField] private int _potency = -1;

    public override bool ShouldActivate(BattleEvent e)
    {
        return e.Type == BattleEvent.EventType.AfterInteraction && e.IsAttack && e.Interactor.IsMyTurn;
    }

    public override void Activate(BattleEvent e, ref CharacterInfo interactor, ref CharacterInfo target)
    {
        target.Statuses.Stack<CharacterStatus_StrengthThisTurn>(_potency);
        target.Statuses.Stack<CharacterStatus_DefenseThisTurn>(_potency);
    }
}
