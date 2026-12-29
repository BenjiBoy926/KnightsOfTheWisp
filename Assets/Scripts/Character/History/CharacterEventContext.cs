using System;

public class CharacterEventContext
{
    public bool IsInteractorsTurn => _interactorState.IsMyTurn;
    public BattleEvent.EventType Type => _event.Type;
    public bool IsAttack => _event.IsAttack;

    private readonly BattleEvent _event;
    private readonly CharacterState _interactorState;
    private readonly CharacterState _targetState;

    public CharacterEventContext(BattleEvent @event, CharacterState interactorState, CharacterState targetState)
    {
        _event = @event;
        _interactorState = interactorState;
        _targetState = targetState;
    }

    public bool DidPlayerTurnStart()
    {
        return _event.Type == BattleEvent.EventType.TurnStart && _interactorState.IsPlayerTurn;
    }

    public void Play()
    {
        _interactorState.PlayEvent(this);
        _targetState?.PlayEvent(this);
    }

    public void StackStatusOnTarget<TStatus>(int value) where TStatus : CharacterStatus, new()
    {
        _targetState?.StackStatus<TStatus>(value);
    }

    public void RemoveStatusFromSelf(Type statusType)
    {
        // In TurnStart and UndoRedo events, the InteractorState is the state of the character receiving the event.
        // This method won't work if invoked from the target during an interaction
        _interactorState.RemoveStatus(statusType);
    }
}