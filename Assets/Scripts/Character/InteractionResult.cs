using UnityEngine;

public readonly struct InteractionResult
{
    public readonly CharacterInfo Interactor;
    public readonly CharacterInfo Target;

    public InteractionResult(CharacterInfo interactor, CharacterInfo target)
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
        CharacterInfo interactorInfo = new(interactor);
        CharacterInfo targetInfo = new(target);

        BattleEvent e = BattleEvent.MoveStart(interactor, target);
        Simulate(new(e, interactorInfo, targetInfo));

        targetInfo.Health = target.BaseHealth;
        targetInfo.Energy = target.IsDead ? targetInfo.Energy - 1 : targetInfo.Energy;

        e = BattleEvent.AfterInteraction(interactor, target);
        Simulate(new(e, interactorInfo, targetInfo));

        e = BattleEvent.BeforeMoveEnd(interactor, target);
        Simulate(new(e, interactorInfo, targetInfo));

        e = BattleEvent.AfterMoveEnd(interactor, target);
        Simulate(new(e, interactorInfo, targetInfo));

        interactorInfo.Energy--;

        return new(interactorInfo, targetInfo);
    }

    private static InteractionResult CalculateAttackResult(Character interactor, Character target)
    {
        CharacterInfo interactorInfo = new(interactor);
        CharacterInfo targetInfo = new(target);

        BattleEvent e = BattleEvent.MoveStart(interactor, target);
        Simulate(new(e, interactorInfo, targetInfo));

        targetInfo.Health = CalculateHealthAfterHit(interactorInfo, targetInfo);
        e = BattleEvent.AfterInteraction(interactor, target);
        Simulate(new(e, interactorInfo, targetInfo));

        if (ShouldOtherCounter(interactor, target, targetInfo.Health))
        {
            interactorInfo.Health = CalculateHealthAfterHit(targetInfo, interactorInfo);
            e = BattleEvent.AfterInteraction(target, interactor);
            Simulate(new(e, targetInfo, interactorInfo));
        }

        e = BattleEvent.BeforeMoveEnd(interactor, target);
        Simulate(new(e, interactorInfo, targetInfo));

        e = BattleEvent.AfterMoveEnd(interactor, target);
        Simulate(new(e, interactorInfo, targetInfo));

        interactorInfo.Energy--;

        return new(interactorInfo, targetInfo);
    }

    private static void Simulate(CharacterEventContext context)
    {
        context.InteractorInfo.Character.Abilities.Activate(context);
        context.InteractorInfo.Statuses.Process(context);

        context.TargetInfo.Character.Abilities.Activate(context);
        context.TargetInfo.Statuses.Process(context);
    }

    public static bool ShouldOtherCounter(Character interactor, Character target, int targetHealthAfterHit)
    {
        return interactor.IsRanged == target.IsRanged && targetHealthAfterHit > 0;
    }

    public static int CalculateHealthAfterHit(CharacterInfo attacker, CharacterInfo target)
    {
        int damage = target.Statuses.ModifyIncomingDamage(attacker.Power);
        int health = target.Health - damage;
        return Mathf.Max(0, health);
    }
}