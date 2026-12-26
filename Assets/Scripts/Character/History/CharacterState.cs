using System.Collections;
using UnityEngine;

public class CharacterState
{
    public int Power => Statuses.ModifyBasePower(BasePower);
    public bool IsPlayerTurn => Character.CurrentFactionTurn == Character.PlayerFaction;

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

    public IEnumerator GetApplySequence()
    {
        return Character.GetApplyStateSequence(this);
    }

    public void ActivateAbilitiesAndStatuses(CharacterEventContext context)
    {
        Character.ActivateAbilities(context);
        Statuses.Process(context);
    }
}