using System.Collections;

public class CharacterStatus_DefenseThisTurn : CharacterStatus
{
    public override int GetIncomingDamageOffset()
    {
        return -Value;
    }

    public override void Activate(BattleEvent e)
    {
        // At the end of my turn, remove this status
    }
}
