using System.Collections;

public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    public override int GetOutgoingDamageOffset()
    {
        return Value;
    }

    public override IEnumerator ReceiveEvent(BattleEvent e)
    {
        // End of my turn, remove this status
        yield break;
    }
}
