using DG.Tweening;
using Hellmade.Sound;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Character))]
public class CharacterAttackBehaviour : MonoBehaviour
{
    private const float ApproxFrameDuration = .1f;
    private const int MeleeFrames = 2;
    private const int RangedFrames = 3;

    [SerializeField] private Ease _chargeEase = Ease.InBack;
    [FormerlySerializedAs("_chargeAloneOffset")]
    [SerializeField] private float _chargeDistance = .49f;
    [SerializeField] private float _chargeVerticalOffset = .15f;

    private Character _character;
    private ArrowBlur _arrowBlur;

    private void Awake()
    {
        _character = GetComponent<Character>();
        _arrowBlur = GetComponentInChildren<ArrowBlur>();
    }

    public IEnumerator GetSequence(Character other)
    {
        yield return _character.BeginMoveSequence(other);
        yield return GetAttackAloneSequence(other);
        if (InteractionResult.ShouldOtherCounter(_character, other, other.CurrentHealth))
        {
            yield return other.GetAttackAloneSequence(_character);
        }
        yield return _character.EndMoveSequence(other);
        RemoveDeadCombatantsFromBattlefield(other);
    }
    
    public IEnumerator GetAttackAloneSequence(Character other)
    {
        Vector2 returnPosition = _character.Position;
        yield return GetMeleeSwipeSequence(other);

        transform.DORotateQuaternion(Quaternion.identity, CalculateChargeDuration());
        _character.WalkToPosition(returnPosition);

        Coroutine otherHurtRoutine = CoroutineRunner.Run(this, other.GetHurtSequence(_character));
        while (_character.IsOneShotAnimationPlaying)
        {
            yield return null;
        }

        _character.PlayIdleAnimation();
        yield return otherHurtRoutine;
        yield return _character.SendEvent(BattleEvent.AfterInteraction(_character, other));
    }

    public IEnumerator GetMeleeSwipeSequence(Character other)
    {
        if (_character.IsRanged)
        {
            _character.PlayAttackAnimation(other.Position - _character.Position);
        }
        else
        {
            _character.PlayAttackAnimation();
        }

        yield return ChargeSequence(other);
        if (_character.IsRanged)
        {
            _arrowBlur.Play(other);
        }
        yield return AttackConnectSequence(other);
    }

    private YieldInstruction ChargeSequence(Character other)
    {
        Vector2 chargePosition = CalculateChargePosition(other);

        _character.PlayWindUp();

        float totalChargeDuration = CalculateChargeDuration();
        Vector2Int cellDiff = other.CurrentCell - _character.CurrentCell;
        bool isDiagonal = cellDiff.x != 0 && cellDiff.y != 0;
        if (isDiagonal)
        {
            Vector2 toTarget = (other.Position - _character.Position).normalized;
            Vector2 currentDirection = _character.GetDirection();
            Quaternion rotation = Quaternion.FromToRotation(currentDirection, toTarget);
            transform.DORotateQuaternion(rotation, totalChargeDuration);
        }

        return transform.DOMove(chargePosition, totalChargeDuration)
            .SetEase(_chargeEase)
            .WaitForCompletion();
    }

    private Vector2 CalculateChargePosition(Character other)
    {
        if (_character.IsRanged)
        {
            return CalculateRangedChargePosition(other);
        }
        else
        {
            return CalculateMeleeChargePosition(other);
        }
    }

    private Vector2 CalculateRangedChargePosition(Character other)
    {
        Vector2 direction = (_character.CurrentCellCenter - other.CurrentCellCenter).normalized;
        Vector2 offset = direction * _chargeDistance;
        return _character.Position + offset;
    }

    private Vector2 CalculateMeleeChargePosition(Character other)
    {
        Vector2 otherDirection = other.GetDirection();
        float horizontalOffset = otherDirection.x * _chargeDistance;

        Vector2Int myCell = _character.CurrentCell;
        Vector2Int theirCell = other.CurrentCell;
        float verticalOffset = 0;
        if (myCell.y != theirCell.y)
        {
            float cellDirection = Mathf.Sign(myCell.y - theirCell.y);
            verticalOffset = cellDirection * _chargeVerticalOffset;
        }

        Vector2 offset = new(horizontalOffset, verticalOffset);
        return other.Position + offset;
    }

    private float CalculateChargeDuration()
    {
        int frameCount = _character.IsRanged ? RangedFrames : MeleeFrames;
        return frameCount * ApproxFrameDuration;
    }

    private IEnumerator AttackConnectSequence(Character other)
    {
        _character.PlaySlash();
        _character.SetAnimationSpeed(0);
        yield return other.PlayAttackConnectShake();
        _character.SetAnimationSpeed(1);
    }

    private void RemoveDeadCombatantsFromBattlefield(Character other)
    {
        if (other.ShouldRemoveFromBattlefield())
        {
            other.gameObject.SetActive(false);
        }
        if (_character.ShouldRemoveFromBattlefield())
        {
            _character.gameObject.SetActive(false);
        }
    }
}