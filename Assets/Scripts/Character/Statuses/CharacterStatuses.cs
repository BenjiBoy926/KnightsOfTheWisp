using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatuses
{
    public IReadOnlyCollection<CharacterStatus> All => _statuses.Values;

    private readonly Dictionary<Type, CharacterStatus> _statuses = new();
    private readonly List<CharacterStatus> _statusScratch = new();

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

    public void Remove<TStatus>() where TStatus : CharacterStatus
    {
        Type type = typeof(TStatus);
        _statuses.Remove(type);
    }

    public void Remove(Type type)
    {
        _statuses.Remove(type);
    }

    public void Process(CharacterEventContext context)
    {
        // Status might modify the collection so need to operate on a copy for the iteration
        _statusScratch.Clear();
        _statusScratch.AddRange(_statuses.Values);
        foreach (var status in _statusScratch)
        {
            status.Process(context);
        }
    }

    public int ModifyBaseStrength(int strength)
    {
        float finalStrength = (strength + GetOutgoingDamageOffset()) * GetOutgoingDamageMultiplier();
        return Mathf.RoundToInt(finalStrength);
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
