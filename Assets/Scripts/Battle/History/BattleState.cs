using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BattleState
{
    public int RecordCount => _records.Count;
    public Faction CurrentTurn => _currentTurn;
    public virtual bool IsTurnChange => false;

    [SerializeField] private Faction _currentTurn;
    private readonly List<CharacterInfo> _records = new();

    public void SetCurrentTurn(Faction currentTurn)
    {
        _currentTurn = currentTurn;
    }

    public void AddRecord(Character character)
    {
        CharacterInfo record = new(character);
        _records.Add(record);
    }

    public CharacterInfo GetRecord(int i)
    {
        return _records[i];
    }

    public IEnumerable<IEnumerator> GetAllApplySequences()
    {
        foreach (var record in _records)
        {
            yield return record.GetApplySequence();
        }
    }

    public bool TryGetRecord(Character character, out CharacterInfo outRecord)
    {
        for (int i = 0; i < _records.Count; i++)
        {
            CharacterInfo record = _records[i];
            if (record.Character == character)
            {
                outRecord = record;
                return true;
            }
        }
        outRecord = null;
        return false;
    }
}