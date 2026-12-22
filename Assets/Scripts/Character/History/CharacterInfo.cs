public readonly struct CharacterInfo
{
    public readonly int Health;
    public readonly int Energy;
    public readonly CharacterStatuses Statuses;

    public CharacterInfo(int health, int energy, CharacterStatuses statuses)
    {
        Health = health;
        Energy = energy;
        Statuses = statuses.Clone();
    }
}