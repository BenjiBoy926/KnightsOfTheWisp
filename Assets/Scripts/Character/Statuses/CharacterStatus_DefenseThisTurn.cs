using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatus_DefenseThisTurn : CharacterStatus
{
    [ShowNonSerializedField] private int _defense = 0;

    public override int GetIncomingDamageOffset()
    {
        return -_defense;
    }

    public override IEnumerator ReceiveEvent(BattleEvent e)
    {
        // At the end of my turn, remove this status
        yield break;
    }
}
