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
        // make abilities and statuses modify these infos with this event

        targetInfo.Health = CalculateHealthAfterHit(target.CurrentHealth, interactor.CurrentPower);
        e = BattleEvent.AfterInteraction(interactor, target);
        // make abilities and statuses modify these infos with this event

        interactorInfo.Energy--;
        interactorInfo.Health = ShouldOtherCounter(interactor, target, targetInfo.Health) ?
                CalculateHealthAfterHit(interactor.CurrentHealth, target.CurrentPower) :
                interactor.CurrentHealth;
        e = BattleEvent.AfterInteraction(interactor, target);
        // make abilities and statuses modify these infos with this event

        e = BattleEvent.BeforeMoveEnd(interactor, target);
        // make abilities and statuses modify these infos with this event

        e = BattleEvent.AfterMoveEnd(interactor, target);
        // make abilities and statuses modify these infos with this event

        return new(interactorInfo, targetInfo);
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