using System.Collections;

public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    public override int GetOutgoingDamageOffset()
    {
        return Value;
    }

    public override void Process(BattleEvent e, ref CharacterInfo interactor, ref CharacterInfo target)
    {
        // At the end of my turn remove this status
    }
}
