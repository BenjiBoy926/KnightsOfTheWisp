using UnityEngine;
using static UnityEngine.GraphicsBuffer;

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
        if (!target || interactor == target)
        {
            return CalculateDefendResult(interactor);
        }
        else if (interactor.Faction == target.Faction)
        {
            return CalculateHealResult(interactor, target);
        }
        else
        {
            return CalculateAttackResult(interactor, target);
        }
    }

    private static InteractionResult CalculateDefendResult(Character interactor)
    {
        CharacterState interactorState = new(interactor);

        PlayEvent(BattleEvent.MoveStart(interactor, null), interactorState, null);
        PlayEvent(BattleEvent.AfterInteraction(interactor, null), interactorState, null);
        PlayEvent(BattleEvent.BeforeMoveEnd(interactor, null), interactorState, null);
        PlayEvent(BattleEvent.AfterMoveEnd(interactor, null), interactorState, null);

        interactorState.Energy--;

        return new(interactorState, null);

    }

    private static InteractionResult CalculateHealResult(Character interactor, Character target)
    {
        CharacterState interactorState = new(interactor);
        CharacterState targetState = new(target);

        PlayEvent(BattleEvent.MoveStart(interactor, target), interactorState, targetState);

        targetState.Health = target.BaseHealth;
        targetState.Energy = target.IsDead ? targetState.Energy - 1 : targetState.Energy;

        PlayEvent(BattleEvent.AfterInteraction(interactor, target), interactorState, targetState);
        PlayEvent(BattleEvent.BeforeMoveEnd(interactor, target), interactorState, targetState);
        PlayEvent(BattleEvent.AfterMoveEnd(interactor, target), interactorState, targetState);

        interactorState.Energy--;

        return new(interactorState, targetState);
    }

    private static InteractionResult CalculateAttackResult(Character interactor, Character target)
    {
        CharacterState interactorState = new(interactor);
        CharacterState targetState = new(target);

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

        return new(interactorState, targetState);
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
        int damage = target.ModifyIncomingDamage(attacker.Strength);
        int health = target.Health - damage;
        return Mathf.Max(0, health);
    }
}