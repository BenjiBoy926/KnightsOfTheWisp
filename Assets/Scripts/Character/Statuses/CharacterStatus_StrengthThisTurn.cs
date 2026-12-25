public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    public override int GetOutgoingDamageOffset()
    {
        return Value;
    }

    public override void Process(CharacterEventContext context)
    {
        if (context.DidPlayerTurnStart())
        {
            context.Self.Statuses.Remove(GetType());
        }
    }
}
