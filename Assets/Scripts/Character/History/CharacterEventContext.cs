public class CharacterEventContext
{
    public readonly BattleEvent Event;
    public readonly CharacterInfo InteractorInfo;
    public readonly CharacterInfo TargetInfo;

    public CharacterEventContext(BattleEvent @event, CharacterInfo interactorInfo, CharacterInfo targetInfo)
    {
        Event = @event;
        InteractorInfo = interactorInfo;
        TargetInfo = targetInfo;
    }
}