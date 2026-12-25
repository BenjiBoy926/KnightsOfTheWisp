using System.Collections;

public class CharacterStatus_DefenseThisTurn : CharacterStatus
{
    public override int GetIncomingDamageOffset()
    {
        return -Value;
    }

    public override void Process(CharacterEventContext context)
    {
        if (context.DidPlayerTurnStart())
        {
            context.Self.Statuses.Remove(GetType());
        }
    }
}
