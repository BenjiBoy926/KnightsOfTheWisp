using System.Collections;
using UnityEngine;

public abstract class CharacterStatus : MonoBehaviour
{
    public virtual int GetIncomingDamageOffset()
    {
        return 0;
    }

    public virtual float GetIncomingDamageMultiplier()
    {
        return 1;
    }

    public virtual int GetOutgoingDamageOffset()
    {
        return 0;
    }

    public virtual float GetOutgoingDamageMultiplier()
    {
        return 1;
    }

    public abstract IEnumerator ReceiveEvent(BattleEvent e);
}
