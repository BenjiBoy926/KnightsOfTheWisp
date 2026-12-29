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

        PlayEvent(BattleEvent.MoveStart(interactor, target), interactorState, targetState);

        targetState.Health = target.BaseHealth;
        targetState.Energy = target.IsDead ? targetState.Energy - 1 : targetState.Energy;

        PlayEvent(BattleEvent.AfterInteraction(interactor, target), interactorState, targetState);
        PlayEvent(BattleEvent.BeforeMoveEnd(interactor, target), interactorState, targetState);
        PlayEvent(BattleEvent.AfterMoveEnd(interactor, target), interactorState, targetState);

        interactorState.Energy--;

        return result;
    }

    private static InteractionResult CalculateAttackResult(Character interactor, Character target)
    {
        CharacterState interactorState = new(interactor);
        CharacterState targetState = new(target);
        InteractionResult result = new(interactorState, targetState);

        PlayEvent(BattleEvent.MoveStart(interactor, target), interactorState, targetState);

        targetState.Health = CalculateHealthAfterHit(interactorState, targetState);
        PlayEvent(BattleEvent.AfterInteraction(interactor, target), interactorState, targetState);

        if (ShouldOtherCounter(interactor, target, targetState.Health))
        {
            interactorState.Health = CalculateHealthAfterHit(targetState, interactorState);
            PlayEvent(BattleEvent.AfterInteraction(target, interactor), targetState, interactorState);
        }

        PlayEvent(BattleEvent.BeforeMoveEnd(interactor, target), interactorState, targetState);
        PlayEvent(BattleEvent.AfterMoveEnd(interactor, target), interactorState, targetState);

        interactorState.Energy--;

        return result;
    }

    private static void PlayEvent(BattleEvent e, CharacterState interactor, CharacterState target)
    {
        CharacterEventContext c = new(e, interactor, target);
        c.Play();
    }

    public static bool ShouldOtherCounter(Character interactor, Character target, int targetHealthAfterHit)
    {
        return interactor.IsRanged == target.IsRanged && targetHealthAfterHit > 0;
    }

    public static int CalculateHealthAfterHit(CharacterState attacker, CharacterState target)
    {
        int damage = target.ModifyIncomingDamage(attacker.Power);
        int health = target.Health - damage;
        return Mathf.Max(0, health);
    }
}