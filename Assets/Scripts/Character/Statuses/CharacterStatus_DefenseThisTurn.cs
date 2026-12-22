using System.Collections;

public class CharacterStatus_DefenseThisTurn : CharacterStatus
{
    public override int GetIncomingDamageOffset()
    {
        return -Value;
    }

    public override IEnumerator ReceiveEvent(BattleEvent e)
    {
        // At the end of my turn, remove this status
        yield break;
    }
}
