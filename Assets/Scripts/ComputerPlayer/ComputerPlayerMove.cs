using DG.Tweening;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(ComputerPlayer))]
public class ComputerPlayerMove : MonoBehaviour
{
    [SerializeField, ReadOnly] private Character _character;
    [SerializeField, ReadOnly] private List<Character> _attackableCharacters = new();
    private ComputerPlayer _computerPlayer;
    private readonly HashSet<Vector2Int> _interactionStayableCells = new();

    private void Awake()
    {
        _computerPlayer = GetComponent<ComputerPlayer>();
    }

    public IEnumerator Move(Character character)
    {
        _character = character;
        return Move();
    }

    private IEnumerator Move()
    {
        _character.RefreshRange();
        GetAttackableCharacters(_attackableCharacters);
        if (_attackableCharacters.Count > 0)
        {
            return AttackBestTarget(_attackableCharacters);
        }
        else
        {
            return DefendBestCell();
        }
    }

    private void GetAttackableCharacters(List<Character> attackable)
    {
        attackable.Clear();
        IEnumerable<Character> attackableIterator = _computerPlayer.AllCharacters.Where(IsAttackable);
        attackable.AddRange(attackableIterator);
    }

    private bool IsAttackable(Character target)
    {
        return IsTargettable(target) && IsReachable(target);
    }

    private bool IsReachable(Character target)
    {
        return _character.IsReachable(target.CurrentCell);
    }

    private IEnumerator AttackBestTarget(List<Character> attackable)
    {
        Character target = GetBestTarget(attackable);
        Vector2Int interactionCell = GetBestInteractionStayableCell(target);
        GridSearchResult result = _character.SearchGrid(new GridSearchStrategy.FindPathToCell(interactionCell));
        if (result.ExitNode == null)
        {
            Debug.LogError($"{_character.name} decided to attack {target.name} from the cell {interactionCell}, " +
                $"but no walking path from {_character.CurrentCell} to {interactionCell} could be found.");
            yield break;
        }

        Coroutine initialCameraGlideRoutine = _computerPlayer.CameraFollow(_character.transform);
        yield return _character.WalkToNodeClamped(result.ExitNode);

        _character.RefreshCell();
        int rectDistance = CharacterRange.RectangularDistance(_character.CurrentCell, target.CurrentCell);
        if (rectDistance != _character.InteractionRange)
        {
            Debug.LogError($"{_character.name} could not stay in cell {interactionCell} to attack {target.name}. " +
                $"Stopped at {_character.CurrentCell}");
            yield break;
        }

        yield return initialCameraGlideRoutine;
        _computerPlayer.CameraUnfollow();

        yield return _character.Attack(target);
    }

    private Character GetBestTarget(List<Character> attackable)
    {
        attackable.Sort(CompareTargets);
        return attackable[^1];
    }

    private int CompareTargets(Character a, Character b)
    {
        return GetAttackScore(a).CompareTo(GetAttackScore(b));
    }

    private float GetAttackScore(Character target)
    {
        return GetAttackDamageScore(target);
    }

    private float GetAttackDamageScore(Character target)
    {
        int healthBeforeAttack = target.CurrentHealth;
        int healthAfterAttack = healthBeforeAttack - _character.CurrentStrength;
        int damageDealt = healthBeforeAttack - healthAfterAttack;
        return (float)damageDealt / healthBeforeAttack;
    }

    // NOTE: the results when adding this to the attack score didn't feel "fun" to play against.
    private float GetAttackSelfPreservationScore(Character target)
    {
        if (_character.IsRanged || target.IsRanged)
        {
            return 1;
        }
        int healthAfterHit = target.CurrentHealth - _character.CurrentStrength;
        float percentHealthLoss = (_character.CurrentHealth - healthAfterHit) / _character.CurrentHealth;
        return 1 - percentHealthLoss;
    }

    private IEnumerator DefendBestCell()
    {
        GridSearchResult result = _character.SearchGrid(new GridSearchStrategy.FindPathToNearestEnemy());
        if (result.ExitNode == null)
        {
            Debug.LogError($"{_character.name} could not find any path from {_character.CurrentCell} to any enemy on the grid");
            yield break;
        }

        Coroutine initialCameraGlideRoutine = _computerPlayer.CameraFollow(_character.transform);
        yield return _character.WalkToNodeClamped(result.ExitNode);
        yield return initialCameraGlideRoutine;
        _computerPlayer.CameraUnfollow();
        yield return _character.Defend();
    }

    private bool IsTargettable(Character target)
    {
        return _character != target && _character.Faction != target.Faction && !target.IsDead;
    }

    private Vector2Int GetBestInteractionStayableCell(Character target)
    {
        _character.GetInteractionStayableCells(target, _interactionStayableCells);
        return GetBestStayableCell(_interactionStayableCells);
    }

    private bool IsStayable(Vector2Int cell)
    {
        return _character.IsStayable(cell);
    }

    private Vector2Int GetBestStayableCell(IEnumerable<Vector2Int> cells)
    {
        return cells.Where(IsStayable).OrderByDescending(GetCellScore).FirstOrDefault();
    }

    private float GetCellScore(Vector2Int targetCell)
    {
        bool CanStayInCell(Character other) => other.IsStayable(targetCell);
        int alliesThatCanStayInThisCell = _computerPlayer.AllCharacters.Where(IsAlly).Count(CanStayInCell);
        return -alliesThatCanStayInThisCell;
    }

    private bool IsAlly(Character other)
    {
        return other != _character && other.Faction == _character.Faction;
    }
}