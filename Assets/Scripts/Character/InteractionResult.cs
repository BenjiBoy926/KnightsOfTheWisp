using UnityEngine;

public readonly struct InteractionResult
{
    public readonly CharacterState Interactor;
    public readonly CharacterState Target;

    public InteractionResult(CharacterState interactor, CharacterState target)
    {
        Interactor = interactor;
        Target = target;
    }

    public static InteractionResult Calculate(Character interactor, Character target)
    {
        if (interactor.Faction == target.Faction)
        {
            return CalculateHealResult(interactor, target);
        }
        else
        {
            return CalculateAttackResult(interactor, target);
        }
    }

    private static InteractionResult CalculateHealResult(Character interactor, Character target)
    {
        CharacterState interactorState = new(interactor);
        CharacterState targetState = new(target);
        InteractionResult result = new(interactorState, targetState);

        BattleEvent e = BattleEvent.MoveStart(interactor, target);
        Simulate(e, result);

        targetState.Health = target.BaseHealth;
        targetState.Energy = target.IsDead ? targetState.Energy - 1 : targetState.Energy;

        e = BattleEvent.AfterInteraction(interactor, target);
        Simulate(e, result);

        e = BattleEvent.BeforeMoveEnd(interactor, target);
        Simulate(e, result);

        e = BattleEvent.AfterMoveEnd(interactor, target);
        Simulate(e, result);

        interactorState.Energy--;

        return new(interactorState, targetState);
    }

    private static InteractionResult CalculateAttackResult(Character interactor, Character target)
    {
        CharacterState interactorState = new(interactor);
        CharacterState targetState = new(target);
        InteractionResult result = new(interactorState, targetState);

        BattleEvent e = BattleEvent.MoveStart(interactor, target);
        Simulate(e, result);

        targetState.Health = CalculateHealthAfterHit(interactorState, targetState);
        e = BattleEvent.AfterInteraction(interactor, target);
        Simulate(e, result);

        if (ShouldOtherCounter(interactor, target, targetState.Health))
        {
            interactorState.Health = CalculateHealthAfterHit(targetState, interactorState);
            e = BattleEvent.AfterInteraction(target, interactor);
            Simulate(e, result);
        }

        e = BattleEvent.BeforeMoveEnd(interactor, target);
        Simulate(e, result);

        e = BattleEvent.AfterMoveEnd(interactor, target);
        Simulate(e, result);

        interactorState.Energy--;

        return result;
    }

    private static void Simulate(BattleEvent e, InteractionResult result)
    {
        CharacterEventContext c = new(e, result.Interactor, result.Target);
        c.ActivateAbilitiesAndStatuses();
    }

    public static bool ShouldOtherCounter(Character interactor, Character target, int targetHealthAfterHit)
    {
        return interactor.IsRanged == target.IsRanged && targetHealthAfterHit > 0;
    }

    public static int CalculateHealthAfterHit(CharacterState attacker, CharacterState target)
    {
        int damage = target.Statuses.ModifyIncomingDamage(attacker.Power);
        int health = target.Health - damage;
        return Mathf.Max(0, health);
    }
}