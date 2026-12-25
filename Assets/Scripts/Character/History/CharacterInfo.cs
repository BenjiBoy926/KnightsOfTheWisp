public struct CharacterInfo
{
    public readonly int Power => Statuses.ModifyBasePower(BasePower);

    public int Health;
    public readonly int BasePower;
    public int Energy;
    public readonly CharacterAbilities Abilities;
    public readonly CharacterStatuses Statuses;

    public CharacterInfo(Character character)
    {
        if (character)
        {
            Health = character.CurrentHealth;
            BasePower = character.BasePower;
            Energy = character.CurrentEnergy;
            Abilities = character.Abilities;
            Statuses = character.Statuses.Clone();
        }
        else
        {
            Health = BasePower = Energy = 0;
            Abilities = null;
            Statuses = null;
        }
    }
}