public class CharacterEventContext
{
    // In TurnStart and UndoRedo events, the InteractorState is the state of the character receiving the event
    public CharacterState Self => InteractorState;

    public readonly BattleEvent Event;
    public readonly CharacterState InteractorState;
    public readonly CharacterState TargetState;

    public CharacterEventContext(BattleEvent @event, CharacterState interactorState, CharacterState targetState)
    {
        Event = @event;
        InteractorState = interactorState;
        TargetState = targetState;
    }

    public bool DidPlayerTurnStart()
    {
        return Event.Type == BattleEvent.EventType.TurnStart && Self.IsPlayerTurn;
    }

    public void ActivateAbilitiesAndStatuses()
    {
        InteractorState.ActivateAbilitiesAndStatuses(this);
        TargetState.ActivateAbilitiesAndStatuses(this);
    }
}