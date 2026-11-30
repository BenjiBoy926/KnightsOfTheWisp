using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatuses : MonoBehaviour
{
    private CharacterStatus[] _statuses;

    private void Awake()
    {
        _statuses = GetComponents<CharacterStatus>();
    }

    public IEnumerator ReceiveEvent(BattleEvent e)
    {
        foreach (var status in _statuses)
        {
            yield return status.ReceiveEvent(e);
        }
    }
}
