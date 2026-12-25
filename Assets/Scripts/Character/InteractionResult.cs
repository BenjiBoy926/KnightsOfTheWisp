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
        interactorInfo.Energy--;

        CharacterInfo targetInfo = new(target)
        {
            Health = target.BaseHealth,
            Energy = target.IsDead ? target.CurrentEnergy - 1 : target.CurrentEnergy
        };

        return new(interactorInfo, targetInfo);
    }

    private static InteractionResult CalculateAttackResult(Character interactor, Character target)
    {
        CharacterInfo interactorInfo = new(interactor);
        CharacterInfo targetInfo = new(target);

        BattleEvent e = BattleEvent.MoveStart(interactor, target);
        Simulate(e, ref interactorInfo, ref targetInfo);

        targetInfo.Health = CalculateHealthAfterHit(target.CurrentHealth, interactor.CurrentPower);
        e = BattleEvent.AfterInteraction(interactor, target);
        Simulate(e, ref interactorInfo, ref targetInfo);

        if (ShouldOtherCounter(interactor, target, targetInfo.Health))
        {
            interactorInfo.Health = CalculateHealthAfterHit(interactorInfo.Health, targetInfo.Power);
            e = BattleEvent.AfterInteraction(target, interactor);
            Simulate(e, ref targetInfo, ref interactorInfo);
        }

        e = BattleEvent.BeforeMoveEnd(interactor, target);
        Simulate(e, ref interactorInfo, ref targetInfo);

        e = BattleEvent.AfterMoveEnd(interactor, target);
        Simulate(e, ref interactorInfo, ref targetInfo);

        interactorInfo.Energy--;

        return new(interactorInfo, targetInfo);
    }

    private static void Simulate(BattleEvent e, ref CharacterInfo interactorInfo, ref CharacterInfo targetInfo)
    {
        interactorInfo.Abilities.Activate(e, ref interactorInfo, ref targetInfo);
        interactorInfo.Statuses.Process(e, ref interactorInfo, ref targetInfo);

        targetInfo.Abilities.Activate(e, ref interactorInfo, ref targetInfo);
        targetInfo.Statuses.Process(e, ref interactorInfo, ref targetInfo);
    }

    public static bool ShouldOtherCounter(Character interactor, Character target, int targetHealthAfterHit)
    {
        return interactor.IsRanged == target.IsRanged && targetHealthAfterHit > 0;
    }

    private static int CalculateHealthAfterHit(int health, int power)
    {
        return Mathf.Max(0, health - power);
    }
}