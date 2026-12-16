using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Character))]
public class CharacterWalker : MonoBehaviour
{
    [SerializeField] private float _speed = 5;
    private readonly List<Vector2Int> _path = new();
    private Character _character;

    private void Awake()
    {
        _character = GetComponent<Character>();
    }

    public Coroutine WalkToNodeClamped(Node node)
    {
        BuildPathClamped(node, _path);
        CoroutineRunner.StopAll(this);
        return CoroutineRunner.Run(this, GetWalkOnPathSequence(_path));
    }

    public Coroutine WalkToPosition(Vector2 position)
    {
        CoroutineRunner.StopAll(this);
        return CoroutineRunner.Run(this, GetWalkToPositionSequence(position));
    }

    private IEnumerator GetWalkOnPathSequence(List<Vector2Int> path)
    {
        _character.SetIsRunning(true);
        for (int i = 0; i < path.Count; i++)
        {
            Vector2Int nextCell = path[i];
            yield return WalkToCellInPath(nextCell);
        }
        _character.SetIsRunning(false);
    }

    private YieldInstruction WalkToCellInPath(Vector2Int cell)
    {
        Vector2 nextPosition = _character.CellToWorld(cell);
        _character.LookAtHorizontal(nextPosition);
        return MoveToPosition(nextPosition);
    }

    private IEnumerator GetWalkToPositionSequence(Vector2 position)
    {
        _character.SetIsRunning(true);
        yield return MoveToPosition(position);
        _character.SetIsRunning(false);
    }

    private YieldInstruction MoveToPosition(Vector2 position)
    {
        return _character.transform.DOMove(position, _speed)
            .SetSpeedBased()
            .SetEase(Ease.Linear)
            .WaitForCompletion();
    }

    private void BuildPathClamped(Node node, List<Vector2Int> path)
    {
        path.Clear();
        while (node != null)
        {
            if (node.StepsFromStart <= _character.TraversalRange)
            {
                path.Add(node.Cell);
            }
            node = node.Parent;
        }
        path.Reverse();
        TrimOccupiedCellsInPath(path);
    }

    private void TrimOccupiedCellsInPath(List<Vector2Int> path)
    {
        Vector2Int finalCell = path[^1];
        while (path.Count > 0 && !_character.CouldStayInCell(finalCell))
        {
            path.RemoveAt(path.Count - 1);
            finalCell = path[^1];
        }
    }
}