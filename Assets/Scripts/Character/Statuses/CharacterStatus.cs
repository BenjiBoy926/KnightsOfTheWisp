using System.Collections;

public abstract class CharacterStatus
{
    public int Value => _value;

    private int _value = 0;

    public virtual void Stack(int value)
    {
        _value += value;
    }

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

    public abstract bool ShouldRespondTo(BattleEvent e);
    public abstract IEnumerator RespondTo(BattleEvent e);
}
