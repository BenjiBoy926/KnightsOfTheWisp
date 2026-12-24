using System.Collections;

public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    public override int GetOutgoingDamageOffset()
    {
        return Value;
    }

    public override void Activate(BattleEvent e)
    {
        // End of my turn, remove this status
    }
}
