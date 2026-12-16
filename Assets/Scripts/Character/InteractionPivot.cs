using UnityEngine;

public readonly struct InteractionPivot
{
    public readonly Vector2 Interactor;
    public readonly Vector2 Target;

    private InteractionPivot(Vector2 interactorPivot, Vector2 targetPivot)
    {
        Interactor = interactorPivot;
        Target = targetPivot;
    }

    public static InteractionPivot Calculate(Character interactor, Character target)
    {
        if (!interactor)
            return new();
        if (!target)
            return new(interactor.CurrentCellCenter, Vector2.zero);
        if (interactor.IsRanged && interactor.Faction != target.Faction)
            return NoOffsets(interactor, target);

        Vector2Int interactorCell = interactor.CurrentCell;
        Vector2Int targetCell = target.CurrentCell;
        if (interactorCell.x != targetCell.x)
        {
            return NoOffsets(interactor, target);
        }

        Vector2 targetDirection = target.GetDirection();
        float horizontalOffset = targetDirection.x * interactor.VerticalInteractionOffset.x;
        float verticalOffset = Mathf.Sign(targetCell.y - interactorCell.y) * interactor.VerticalInteractionOffset.y;
        Vector2 interactorOffset = new(horizontalOffset, verticalOffset);
        Vector2 interactorPosition = interactor.CurrentCellCenter + interactorOffset;
        return new(interactorPosition, target.CurrentCellCenter);
    }

    public static InteractionPivot NoOffsets(Character interactor, Character target)
    {
        return new(interactor.CurrentCellCenter, target.CurrentCellCenter);
    }
}