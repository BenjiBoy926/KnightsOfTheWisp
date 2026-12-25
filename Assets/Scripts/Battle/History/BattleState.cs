using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BattleState
{
    public int CharacterStateCount => _characterStates.Count;
    public Faction CurrentTurn => _currentTurn;
    public virtual bool IsTurnChange => false;

    [SerializeField] private Faction _currentTurn;
    private readonly List<CharacterState> _characterStates = new();

    public void SetCurrentTurn(Faction currentTurn)
    {
        _currentTurn = currentTurn;
    }

    public void AddCharacterState(Character character)
    {
        CharacterState state = new(character);
        _characterStates.Add(state);
    }

    public CharacterState GetCharacterState(int i)
    {
        return _characterStates[i];
    }

    public IEnumerable<IEnumerator> GetAllApplySequences()
    {
        foreach (var state in _characterStates)
        {
            yield return state.GetApplySequence();
        }
    }

    public bool TryGetCharacterState(Character character, out CharacterState outState)
    {
        for (int i = 0; i < _characterStates.Count; i++)
        {
            CharacterState state = _characterStates[i];
            if (state.Character == character)
            {
                outState = state;
                return true;
            }
        }
        outState = null;
        return false;
    }
}