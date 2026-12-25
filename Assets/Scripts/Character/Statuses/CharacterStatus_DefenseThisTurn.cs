using System.Collections;

public class CharacterStatus_DefenseThisTurn : CharacterStatus
{
    public override int GetIncomingDamageOffset()
    {
        return -Value;
    }

    public override void Process(CharacterEventContext context)
    {
        if (context.Event.Type == BattleEvent.EventType.TurnStart && !context.InteractorState.Character.IsMyTurn)
        {
            context.InteractorState.Statuses.Remove(GetType());
        }
    }
}
