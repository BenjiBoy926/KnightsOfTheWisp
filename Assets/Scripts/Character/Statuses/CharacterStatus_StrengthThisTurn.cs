using System.Collections;

public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    public override int GetOutgoingDamageOffset()
    {
        return Value;
    }

    public override void Process(CharacterEventContext context)
    {
        // At the end of my turn remove this status
    }
}
