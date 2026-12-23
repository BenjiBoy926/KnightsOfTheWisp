using System.Collections;

public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    public override int GetOutgoingDamageOffset()
    {
        return Value;
    }

    public override bool ShouldRespondTo(BattleEvent e)
    {
        return false;
    }

    public override IEnumerator RespondTo(BattleEvent e)
    {
        // End of my turn, remove this status
        yield break;
    }
}
