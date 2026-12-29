using System;
using System.Collections;
using UnityEngine;

public class CharacterState
{
    public int Strength => _statuses.ModifyBaseStrength(_baseStrength);
    public bool IsPlayerTurn => Character.CurrentFactionTurn == Character.PlayerFaction;
    public Faction Faction => Character ? Character.Faction : null;
    public bool IsAlive => Character && Character.IsAlive;
    public Vector2Int CurrentCell => Character ? Character.CurrentCell : default;
    public int CurrentHealth => Character ? Character.CurrentHealth : default;
    public bool IsMyTurn => Character ? Character.IsMyTurn : false;

    public readonly Character Character;
    public int Health;
    public int Energy;
    public readonly Vector2 Direction;
    public readonly Vector2Int Cell;

    private readonly int _baseStrength;
    private readonly CharacterStatuses _statuses;

    public CharacterState(Character character)
    {
        Character = character;
        if (character)
        {
            Health = character.CurrentHealth;
            Energy = character.CurrentEnergy;
            Direction = character.GetDirection();
            Cell = character.CurrentCell;

            _baseStrength = character.BaseStrength;
            _statuses = character.CloneStatuses();
        }
    }

    public void Apply()
    {
        if (Character)
        {
            Character.SetHealth(Health);
            Character.SetEnergy(Energy);
            Character.SetStatuses(_statuses.Clone());
        }
    }

    public IEnumerator GetApplySequence()
    {
        return Character.GetApplyStateSequence(this);
    }

    public void StackStatus<TStatus>(int amount) where TStatus : CharacterStatus, new()
    {
        _statuses.Stack<TStatus>(amount);
    }

    public void RemoveStatus(Type type)
    {
        _statuses.Remove(type);
    }

    public int ModifyIncomingDamage(int damage)
    {
        return _statuses.ModifyIncomingDamage(damage);
    }

    public void PlayEvent(CharacterEventContext context)
    {
        Character.ActivateAbilities(context);
        _statuses.Process(context);
    }
}