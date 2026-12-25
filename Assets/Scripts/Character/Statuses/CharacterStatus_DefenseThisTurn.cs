using System.Collections;

public class CharacterStatus_DefenseThisTurn : CharacterStatus
{
    public override int GetIncomingDamageOffset()
    {
        return -Value;
    }

    public override void Process(CharacterEventContext context)
    {
        // At the end of my turn remove this status
    }
}
