public class CharacterEventContext
{
    public readonly BattleEvent Event;
    public readonly CharacterState InteractorState;
    public readonly CharacterState TargetState;

    public CharacterEventContext(BattleEvent @event, CharacterState interactorState, CharacterState targetState)
    {
        Event = @event;
        InteractorState = interactorState;
        TargetState = targetState;
    }
}