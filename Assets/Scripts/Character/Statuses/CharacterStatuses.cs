using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatuses
{
    public IReadOnlyCollection<CharacterStatus> All => _statuses.Values;

    private readonly Dictionary<Type, CharacterStatus> _statuses = new();

    public TStatus Stack<TStatus>(int value) where TStatus : CharacterStatus, new()
    {
        Type type = typeof(TStatus);
        if (!_statuses.ContainsKey(type))
        {
            _statuses[type] = new TStatus();
        }
        _statuses[type].Stack(value);
        return _statuses[type] as TStatus;
    }

    public bool ShouldRespondTo(BattleEvent e)
    {
        foreach (var status in _statuses.Values)
        {
            if (status.ShouldRespondTo(e))
            {
                return true;
            }
        }
        return false;
    }

    public IEnumerator RespondTo(BattleEvent e)
    {
        foreach (var status in _statuses.Values)
        {
            if (status.ShouldRespondTo(e))
            {
                yield return status.RespondTo(e);
            }
        }
    }

    public int ModifyBasePower(int power)
    {
        float finalPower = (power + GetOutgoingDamageOffset()) * GetOutgoingDamageMultiplier();
        return Mathf.RoundToInt(finalPower);
    }

    public int ModifyIncomingDamage(int damage)
    {
        float finalDamage = (damage + GetIncomingDamageOffset()) * GetIncomingDamageMultiplier();
        return Mathf.RoundToInt(finalDamage);
    }

    public CharacterStatuses Clone()
    {
        CharacterStatuses clone = new();
        foreach (var kvp in _statuses)
        {
            clone._statuses.Add(kvp.Key, kvp.Value.Clone());
        }
        return clone;
    }

    private int GetIncomingDamageOffset()
    {
        int offset = 0;
        foreach (var status in _statuses.Values)
        {
            offset += status.GetIncomingDamageOffset();
        }
        return offset;
    }

    private float GetIncomingDamageMultiplier()
    {
        float multiplier = 1;
        foreach (var status in _statuses.Values)
        {
            multiplier *= status.GetIncomingDamageMultiplier();
        }
        return multiplier;
    }

    private int GetOutgoingDamageOffset()
    {
        int offset = 0;
        foreach (var status in _statuses.Values)
        {
            offset += status.GetOutgoingDamageOffset();
        }
        return offset;
    }

    private float GetOutgoingDamageMultiplier()
    {
        float multiplier = 1;
        foreach (var status in _statuses.Values)
        {
            multiplier *= status.GetOutgoingDamageMultiplier();
        }
        return multiplier;
    }

}
