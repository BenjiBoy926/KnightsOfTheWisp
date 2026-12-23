using System.Collections;

public class CharacterStatus_DefenseThisTurn : CharacterStatus
{
    public override int GetIncomingDamageOffset()
    {
        return -Value;
    }

    public override bool ShouldRespondTo(BattleEvent e)
    {
        return false;
    }

    public override IEnumerator RespondTo(BattleEvent e)
    {
        // At the end of my turn, remove this status
        yield break;
    }
}
