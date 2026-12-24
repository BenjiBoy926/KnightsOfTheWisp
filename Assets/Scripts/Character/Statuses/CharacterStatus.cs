using System;
using System.Collections;
using System.Reflection;

public abstract class CharacterStatus
{
    public int Value => _value;

    private int _value = 0;
    private readonly Type[] _noParameters = new Type[0];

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

    public CharacterStatus Clone()
    {
        Type type = GetType();
        ConstructorInfo constructor = type.GetConstructor(_noParameters);
        object instance = constructor.Invoke(null);
        CharacterStatus clone = instance as CharacterStatus;
        CopyTo(clone);
        return clone;
    }

    public virtual void CopyTo(CharacterStatus other)
    {
        other._value = _value;
    }

    public abstract bool ShouldRespondTo(BattleEvent e);
    public abstract IEnumerator RespondTo(BattleEvent e);
}
