using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatuses : MonoBehaviour
{
    private readonly Dictionary<Type, CharacterStatus> _statuses = new();

    public TStatus AddStatus<TStatus>() where TStatus : CharacterStatus
    {
        Type type = typeof(TStatus);
        if (!_statuses.ContainsKey(type))
        {
            _statuses[type] = gameObject.AddComponent<TStatus>();
        }
        return _statuses[type] as TStatus;
    }

    public IEnumerator ReceiveEvent(BattleEvent e)
    {
        foreach (var status in _statuses.Values)
        {
            yield return status.ReceiveEvent(e);
        }
    }
}
