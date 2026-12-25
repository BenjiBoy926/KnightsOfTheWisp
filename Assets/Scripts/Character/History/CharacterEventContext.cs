public class CharacterEventContext
{
    public readonly BattleEvent Event;
    public readonly CharacterInfo Interactor;
    public readonly CharacterInfo Target;

    public CharacterEventContext(BattleEvent @event, CharacterInfo interactor, CharacterInfo target)
    {
        Event = @event;
        Interactor = interactor;
        Target = target;
    }
}