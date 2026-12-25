using System.Collections;

public class CharacterStatus_DefenseThisTurn : CharacterStatus
{
    public override int GetIncomingDamageOffset()
    {
        return -Value;
    }

    public override void Process(CharacterEventContext context)
    {
        if (context.Event.Type == BattleEvent.EventType.TurnStart && !context.InteractorInfo.Character.IsMyTurn)
        {
            context.InteractorInfo.Statuses.Remove(GetType());
        }
    }
}
