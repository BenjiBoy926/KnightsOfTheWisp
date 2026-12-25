public class CharacterStatus_StrengthThisTurn : CharacterStatus
{
    public override int GetOutgoingDamageOffset()
    {
        return Value;
    }

    public override void Process(CharacterEventContext context)
    {
        // Wait, we may need to change when the character states are recorded until after the event to get all these changes in
        if (context.Event.Type == BattleEvent.EventType.TurnStart && !context.InteractorState.Character.IsMyTurn)
        {
            context.InteractorState.Statuses.Remove(GetType());
        }
    }
}
