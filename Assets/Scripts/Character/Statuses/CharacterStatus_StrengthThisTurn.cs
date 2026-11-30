using NaughtyAttributes;
using System.Collections;
using UnityEngine;

public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    [ShowNonSerializedField] private int _strength = 0;

    public override int GetOutgoingDamageOffset()
    {
        return _strength;
    }

    public override IEnumerator ReceiveEvent(BattleEvent e)
    {
        // End of my turn, remove this status
        yield break;
    }
}
