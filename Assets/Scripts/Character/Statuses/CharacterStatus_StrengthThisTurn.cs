public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    public override int GetOutgoingDamageOffset()
    {
        return Value;
    }

    public override void Process(CharacterEventContext context)
    {
        // NOTE: this means the status will clear even if applied at the end of the enemy turn.
        // Feels a little odd, but there are weird things about other approaches too, so for now
        // we just do this because it is the most straightforward
        if (context.DidPlayerTurnStart())
        {
            context.Self.Statuses.Remove(GetType());
        }
    }
}
