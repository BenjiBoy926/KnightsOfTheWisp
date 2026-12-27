using System;
using System.Collections;
using UnityEngine;

public class CharacterState
{
    public int Power => Statuses.ModifyBasePower(BasePower);
    public bool IsPlayerTurn => Character.CurrentFactionTurn == Character.PlayerFaction;
    public Faction Faction => Character ? Character.Faction : null;
    public bool IsAlive => Character && Character.IsAlive;
    public Vector2Int CurrentCell => Character ? Character.CurrentCell : default;
    public int CurrentHealth => Character ? Character.CurrentHealth : default;

    public readonly Character Character;
    public int Health;
    public readonly int BasePower;
    public int Energy;
    public readonly CharacterStatuses Statuses;
    public readonly Vector2 Direction;
    public readonly Vector2Int Cell;

    public CharacterState(Character character)
    {
        Character = character;
        if (character)
        {
            Health = character.CurrentHealth;
            BasePower = character.BasePower;
            Energy = character.CurrentEnergy;
            Statuses = character.CloneStatuses();
            Direction = character.GetDirection();
            Cell = character.CurrentCell;
        }
    }

    public void Apply()
    {
        if (Character)
        {
            Character.SetHealth(Health);
            Character.SetEnergy(Energy);
            Character.SetStatuses(Statuses.Clone());
        }
    }

    public IEnumerator GetApplySequence()
    {
        return Character.GetApplyStateSequence(this);
    }

    public void StackStatus<TStatus>(int amount) where TStatus : CharacterStatus, new()
    {
        Statuses.Stack<TStatus>(amount);
    }

    public void RemoveStatus(Type type)
    {
        Statuses.Remove(type);
    }

    public int ModifyIncomingDamage(int damage)
    {
        return Statuses.ModifyIncomingDamage(damage);
    }

    public void PlayEvent(CharacterEventContext context)
    {
        Character.ActivateAbilities(context);
        Statuses.Process(context);
    }
}