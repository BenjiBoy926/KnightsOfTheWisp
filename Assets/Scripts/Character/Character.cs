using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(CharacterStats))]
[RequireComponent(typeof(CharacterRange))]
[RequireComponent(typeof(GridSearch))]
[RequireComponent(typeof(CharacterWalker))]
[RequireComponent(typeof(CharacterMovePreview))]
[RequireComponent(typeof(CharacterAttackBehaviour))]
[RequireComponent(typeof(CharacterHurtBehaviour))]
[RequireComponent(typeof(CharacterDefendBehaviour))]
[RequireComponent(typeof(CharacterHealBehaviour))]
[RequireComponent(typeof(CharacterBeHealedBehaviour))]
[RequireComponent(typeof(CharacterCancelBehaviour))]
[RequireComponent(typeof(CharacterUndoRedoBehaviour))]
[RequireComponent(typeof(CharacterSpeech))]
[RequireComponent(typeof(CharacterFootfallAudio))]
public class Character : MonoBehaviour
{
    // ── Properties ───────────────────────────────────────────────────────

    // Self
    public string Name => _name;
    public Sprite Icon => _icon;
    public bool IsInBattle => gameObject.activeSelf;
    public bool IsRanged => _isRanged;
    public float MoveToCellCenterDuration => _moveToCellPivotDuration;
    public int InteractionRange => _isRanged ? 2 : 1;
    public Vector2 Position
    {
        get => transform.position;
        set => transform.position = value;
    }
    public static bool IsAnyCharacterActing => _actingCharacters.Count > 0;
    public bool IsAbleToMove => !IsDead && _stats.CurrentEnergy > 0;
    public bool IsMyTurn => _battle.CurrentFactionTurn == _faction;

    // Faction
    public Faction Faction => _faction;
    public bool CanBeRevived => _faction.CanBeRevived;

    // UIStyle
    public CharacterUIStyle UIStyle => _uiStyle;
    public Color EnergyNormalColor => _uiStyle.EnergyNormalColor;
    public Color EnergyEmptyColor => _uiStyle.EnergyEmptyColor;
    public Color EnergyNegativeColor => _uiStyle.EnergyNegativeColor;


    // Animator
    public bool IsOneShotAnimationPlaying => _animator.IsOneShotAnimationPlaying;
    public bool IsRunAnimationPlaying => _animator.IsRunAnimationPlaying;

    // Stats
    public int BaseHealth => _stats.BaseHealth;
    public int BaseEnergy => _stats.BaseEnergy;
    public int BasePower => _stats.BasePower;
    public int CurrentHealth => _stats.CurrentHealth;
    public int CurrentPower => _statuses.ModifyBasePower(_stats.BasePower);
    public int CurrentEnergy => _stats.CurrentEnergy;
    public int TraversalRange => _stats.TraversalRange;
    public bool IsDead => _stats.IsDead;
    public bool IsAlive => _stats.IsAlive;

    // Range
    public HashSet<Vector2Int> AllCellsInRange => _range.AllCells;
    public HashSet<Vector2Int> StayableCells => _range.StayableCells;
    public HashSet<Vector2Int> SelectableCells => _range.SelectableCells;

    // Battle
    public float CellWidth => _battle.CellWidth;
    public float CellHeight => _battle.CellHeight;
    public Vector2 CellSize => new(_battle.CellWidth, _battle.CellHeight);
    public Vector2 CurrentCellCenter => _battle.CellToWorld(CurrentCell);
    public Vector2Int CurrentCell => _battle.GetCell(this);
    public HashSet<Character> AllCharactersInBattle => _battle.AllCharacters;

    // ── Fields ───────────────────────────────────────────────────────────

    [SerializeField] private string _name;
    [SerializeField] private Sprite _icon;
    [SerializeField] private Faction _faction;
    [SerializeField] private CharacterUIStyle _uiStyle;
    [SerializeField] private WeaponAudio _weaponAudio;
    [SerializeField] private bool _isRanged;
    [SerializeField] private float _moveToCellPivotDuration = .2f;
    [SerializeField] private Ease _moveToCellPivotEase = Ease.OutQuint;
    [SerializeField] private float _verticalInteractionOffset = .4f;

    private CharacterAnimator _animator;
    private CharacterAppearance _appearance;
    private CharacterUI _ui;
    private CharacterStats _stats;
    private CharacterRange _range;
    private GridSearch _gridSearch;
    private CharacterWalker _walker;
    private CharacterMovePreview _preview;
    private CharacterAttackBehaviour _attackBehaviour;
    private CharacterHurtBehaviour _hurtBehaviour;
    private CharacterDefendBehaviour _defendBehaviour;
    private CharacterHealBehaviour _healBehaviour;
    private CharacterBeHealedBehaviour _beHealedBehaviour;
    private CharacterCancelBehaviour _cancelBehaviour;
    private CharacterUndoRedoBehaviour _undoRedoBehaviour;
    private CharacterSpeech _speech;
    private CharacterFootfallAudio _footfallAudio;
    private CharacterAbilities _abilities;
    private CharacterStatuses _statuses;
    private Battle _battle;
    private static readonly HashSet<Character> _actingCharacters = new();

    // ── Unity Lifecycle ──────────────────────────────────────────────────

    private void Awake()
    {
        _animator = GetComponentInChildren<CharacterAnimator>();
        _appearance = GetComponentInChildren<CharacterAppearance>();
        _ui = GetComponentInChildren<CharacterUI>();
        _stats = GetComponent<CharacterStats>();
        _range = GetComponent<CharacterRange>();
        _gridSearch = GetComponent<GridSearch>();
        _walker = GetComponent<CharacterWalker>();
        _preview = GetComponent<CharacterMovePreview>();
        _attackBehaviour = GetComponent<CharacterAttackBehaviour>();
        _hurtBehaviour = GetComponent<CharacterHurtBehaviour>();
        _defendBehaviour = GetComponent<CharacterDefendBehaviour>();
        _healBehaviour = GetComponent<CharacterHealBehaviour>();
        _beHealedBehaviour = GetComponent<CharacterBeHealedBehaviour>();
        _cancelBehaviour = GetComponent<CharacterCancelBehaviour>();
        _undoRedoBehaviour = GetComponent<CharacterUndoRedoBehaviour>();
        _speech = GetComponent<CharacterSpeech>();
        _footfallAudio = GetComponent<CharacterFootfallAudio>();
        _abilities = GetComponentInChildren<CharacterAbilities>();
        _statuses = GetComponentInChildren<CharacterStatuses>();
    }

    private void OnEnable()
    {
        if (_battle)
        {
            _battle.Register(this);
        }
    }

    private void OnDisable()
    {
        if (_battle)
        {
            _battle.Unregister(this);
        }
        _actingCharacters.Remove(this);
    }

    // ── Self ─────────────────────────────────────────────────────────────

    public void SetBattle(Battle battle)
    {
        _battle = battle;
    }

    public void SetIsActing(bool isActing)
    {
        if (isActing)
        {
            _actingCharacters.Add(this);
        }
        else
        {
            _actingCharacters.Remove(this);
        }
    }

    public Coroutine Attack(Character other)
    {
        CoroutineRunner.StopAll(this);
        IEnumerator sequence = _attackBehaviour.GetSequence(other);
        return CoroutineRunner.Run(this, sequence);
    }

    public Coroutine Defend()
    {
        CoroutineRunner.StopAll(this);
        IEnumerator sequence = _defendBehaviour.GetSequence();
        return CoroutineRunner.Run(this, sequence);
    }

    public Coroutine Heal(Character other)
    {
        CoroutineRunner.StopAll(this);
        IEnumerator sequence = _healBehaviour.GetSequence(other);
        return CoroutineRunner.Run(this, sequence);
    }

    public Coroutine BeHealed(Character other)
    {
        CoroutineRunner.StopAll(this);
        IEnumerator sequence = _beHealedBehaviour.GetSequence(other);
        return CoroutineRunner.Run(this, sequence);
    }

    public Coroutine Cancel()
    {
        CoroutineRunner.StopAll(this);
        IEnumerator sequence = _cancelBehaviour.GetSequence();
        return CoroutineRunner.Run(this, sequence);
    }

    public IEnumerator BeginMoveSequence(Character other)
    {
        SetIsActing(true);
        RefreshCell();

        LookAtHorizontal(other);
        if (other && other.IsAlive && CurrentCell.x != other.CurrentCell.x)
        {
            other.LookAtHorizontal(this);
        }

        if (other && other.IsAlive)
        {
            other.MoveToCellPivot(this);
        }
        yield return MoveToCellPivot(other);
        yield return SendEvent(BattleEvent.MoveStart(this, other));
    }

    public IEnumerator EndMoveSequence(Character other)
    {
        yield return SendEvent(BattleEvent.BeforeMoveEnd(this, other));

        ChangeEnergy(-1);

        if (other && other.CurrentCell.x == CurrentCell.x)
        {
            if (other.IsAlive)
            {
                other.MoveToCellCenter();
            }
            yield return MoveToCellCenter();
        }

        if (other)
        {
            other.FadeAppearanceToTargetState();
        }
        yield return FadeAppearanceToTargetState();
        yield return SendEvent(BattleEvent.AfterMoveEnd(this, other));

        if (other)
        {
            RecordMoveWith(other);
        }
        else
        {
            RecordMove();
        }
        SetIsActing(false);
        _battle.NotifyCharacterMoveFinished(this, other);
    }

    public YieldInstruction MoveToCellPivot(Character other)
    {
        return MoveTo(GetInteractionPivot(other));
    }

    public Vector2 GetInteractionPivot(Character other)
    {
        if (!other)
            return CurrentCellCenter;
        if (_isRanged && other.IsRanged && other.Faction != _faction)
            return CurrentCellCenter;

        Vector2Int myCell = CurrentCell;
        Vector2Int otherCell = other.CurrentCell;
        if (myCell.x != otherCell.x)
        {
            return CurrentCellCenter;
        }

        Vector2 otherDirection = other.GetDirection();
        float horizontalOffset = otherDirection.x * _verticalInteractionOffset;
        float verticalOffset = Mathf.Sign(otherCell.y - myCell.y) * _verticalInteractionOffset;
        return CurrentCellCenter + new Vector2(horizontalOffset, verticalOffset);
    }

    public YieldInstruction MoveToCellCenter()
    {
        return MoveTo(CurrentCellCenter);
    }

    private YieldInstruction MoveTo(Vector2 position)
    {
        return CoroutineRunner.Run(this, GetMoveSequence(position));
    }

    private IEnumerator GetMoveSequence(Vector2 position)
    {
        SetIsRunning(true); 
        yield return transform.DOMove(position, _moveToCellPivotDuration)
            .SetEase(_moveToCellPivotEase)
            .WaitForCompletion();
        SetIsRunning(false);
    }

    public IEnumerator SendEvent(BattleEvent e)
    {
        yield return ReceiveEvent(e);
        if (e.Target)
        {
            yield return e.Target.ReceiveEvent(e);
        }
        yield return _battle.ReceiveEvent(e);
    }

    public IEnumerator ReceiveEvent(BattleEvent e)
    {
        yield return _abilities.GetActivationSequence(e);
        yield return _statuses.ReceiveEvent(e);
    }

    public void LookAtHorizontal(Character character)
    {
        if (!character)
            return;

        if (CurrentCell.x == character.CurrentCell.x)
        {
            SetDirection(-character.GetDirection());
        }
        else
        {
            LookAtHorizontal(character.Position);
        }
    }

    public void LookAtHorizontal(Vector2 position)
    {
        Vector2 direction = position - Position;
        direction.y = 0;
        if (!Mathf.Approximately(direction.x, 0))
        {
            SetDirection(direction);
        }
    }

    public void PlayIdleAnimation()
    {
        SetIsRunning(false);
        _animator.PlayLoopingAnimation();
    }

    public bool IsEnemyInCell(Vector2Int cell, out Character enemy)
    {
        enemy = GetOccupant(cell);
        return enemy && enemy.Faction != _faction;
    }

    public bool IsAllyInCell(Vector2Int cell)
    {
        Character occupant = GetOccupant(cell);
        return occupant && occupant != this && occupant.Faction == _faction;
    }

    public bool CouldStayInCell(Vector2Int cell)
    {
        Character occupant = GetOccupant(cell);
        return !occupant || occupant == this;
    }

    public bool ShouldRemoveFromBattlefield()
    {
        return IsDead && !_faction.CanBeRevived;
    }

    public CharacterState ReadState()
    {
        return new(_animator.GetDirection(), CurrentCell, new(_stats.CurrentHealth, _stats.CurrentEnergy));
    }

    // ── Faction ──────────────────────────────────────────────────────────

    public void RegisterAsCommander()
    {
        _faction.RegisterCommander(this);
    }

    public void UnregisterAsCommander()
    {
        _faction.UnregisterCommander(this);
    }

    // -- UI Theme -------------------------------------------------------

    public Sprite GetHeartSprite(int currentHealth)
    {
        return _uiStyle.GetHeartSprite(currentHealth, BaseHealth);
    }

    public Color GetHealthColor(int currentHealth)
    {
        return _uiStyle.GetHealthColor(currentHealth, BaseHealth);
    }

    public Sprite GetPowerIcon()
    {
        return _uiStyle.GetPowerIcon(_isRanged);
    }

    public Color GetPowerColor(int currentPower)
    {
        return _uiStyle.GetPowerColor(currentPower, BasePower);
    }

    public Color GetEnergyColor(int currentEnergy)
    {
        return _uiStyle.GetEnergyColor(currentEnergy);
    }

    // -- Weapon Audio -------------------------------------

    public void PlayWindUp()
    {
        _weaponAudio.PlayWindUp();
    }

    public void PlaySlash()
    {
        _weaponAudio.PlaySlash();
    }

    public void PlayHit()
    {
        _weaponAudio.PlayHit();
    }

    // ── Animator ─────────────────────────────────────────────────────────

    public void SetAnimationSpeed(float speed)
    {
        _animator.SetSpeed(speed);
    }

    public Coroutine PlayAttackAnimation(Vector2 direction)
    {
        return _animator.Attack(direction);
    }

    public Coroutine PlayAttackAnimation()
    {
        return _animator.Attack();
    }

    public Coroutine PlayHurtAnimation()
    {
        return _animator.Hurt();
    }

    public Coroutine PlayDieAnimation()
    {
        return _animator.Die(); 
    }

    public void SetDirection(Vector2 direction)
    {
        _animator.SetDirection(direction);
    }

    public Vector2 GetDirection()
    {
        return _animator.GetDirection();
    }

    public void SetIsRunning(bool isRunning)
    {
        _animator.SetIsRunning(isRunning);
    }

    // -- Appearance -------------------------------------------------------

    public YieldInstruction FadeAppearanceToTargetState()
    {
        return _appearance.FadeToTargetState();
    }

    public YieldInstruction FadeAppearanceToTargetState(float duration)
    {
        return _appearance.FadeToTargetState(duration);
    }

    // ── UI ───────────────────────────────────────────────────────────────

    public void ShowUI()
    {
        _ui.Show();
    }

    public void HideUI()
    {
        _ui.Hide();
    }

    public void Preview(CharacterInfo info)
    {
        _ui.Preview(info);
    }

    public void ClearPreview()
    {
        _ui.ClearPreview();
    }

    public void ShowCurrentHealth()
    {
        _ui.ShowCurrentHealth();
    }

    public void AnimateCurrentEnergy()
    {
        _ui.AnimateCurrentEnergy();
    }

    public void ShowCurrentEnergy()
    {
        _ui.ShowCurrentEnergy();
    }

    public void ShowPower()
    {
        _ui.ShowPower();
    }

    public void ShakeHealthUI()
    {
        _ui.ShakeHealthUI();
    }

    // ── Stats ────────────────────────────────────────────────────────────

    public void TakeDamageFrom(Character other)
    {
        _stats.TakeDamageFrom(other);
    }

    public void RestoreHealth()
    {
        _stats.RestoreHealth();
    }

    public void SetHealth(int health)
    {
        _stats.SetHealth(health);
    }

    public void ChangeEnergy(int delta)
    {
        _stats.ChangeEnergy(delta);
    }

    public void ZeroEnergy()
    {
        _stats.ZeroEnergy();
    }

    public void RefillEnergy()
    {
        _stats.RefillEnergy();
    }

    public void SetEnergy(int energy)
    {
        _stats.SetEnergy(energy);
    }

    // ── Range ────────────────────────────────────────────────────────────

    public void RefreshRange()
    {
        _range.Refresh();
    }

    public void GetInteractionStayableCells(Character other, HashSet<Vector2Int> result)
    {
        _range.GetInteractionStayableCells(other, result);
    }

    public Vector2 ClampToCells(Vector2 position, HashSet<Vector2Int> cells)
    {
        return _range.ClampToCells(position, cells);
    }

    public bool CouldWalkThroughCell(Vector2Int cell)
    {
        return _range.CouldWalkThroughCell(cell);
    }

    public bool IsInRange(Vector2Int cell)
    {
        return _range.Contains(cell);
    }

    public bool IsReachable(Vector2Int cell)
    {
        return _range.IsReachable(cell);
    }

    public bool IsStayable(Vector2Int cell)
    {
        return _range.IsStayable(cell);
    }

    // ── Grid Search ──────────────────────────────────────────────────────

    public GridSearchResult SearchGrid(GridSearchStrategy strategy)
    {
        return _gridSearch.Search(strategy);
    }

    // ── Walker ───────────────────────────────────────────────────────────

    public Coroutine WalkToNodeClamped(Node node)
    {
        return _walker.WalkToNodeClamped(node);
    }

    // ── Move Preview ─────────────────────────────────────────────────────

    public void PreviewInteraction(Character other)
    {
        _preview.PreviewMove(other);
    }

    public void ClearInteractionPreview()
    {
        _preview.Clear();
    }

    // ── Attack Behaviour ─────────────────────────────────────────────────

    public IEnumerator GetAttackAloneSequence(Character other)
    {
        return _attackBehaviour.GetAttackAloneSequence(other);
    }

    // ── Hurt Behaviour ───────────────────────────────────────────────────

    public YieldInstruction PlayAttackConnectShake()
    {
        return _hurtBehaviour.PlayAttackConnectShake();
    }

    public IEnumerator GetHurtSequence(Character attacker)
    {
        return _hurtBehaviour.GetHurtSequence(attacker);
    }

    // ── Undo Redo Behaviour ──────────────────────────────────────────────

    public IEnumerator GetApplyStateSequence(CharacterState state)
    {
        return _undoRedoBehaviour.GetApplyStateSequence(state);
    }

    // -- Speech -------------------------------------------------------

    public Coroutine Say(string text)
    {
        return _speech.Say(text);
    }

    // -- Footfall Audio -------------------------------------------------------

    public void SetFootstepsAudible(bool audible)
    {
        _footfallAudio.enabled = audible;
    }

    // -- Statuses -------------------------------------------------------------

    public TStatus AddStatus<TStatus>() where TStatus : CharacterStatus
    {
        return _statuses.AddStatus<TStatus>();
    }

    // ── Battle ───────────────────────────────────────────────────────────

    public Vector2 CellToWorld(Vector2Int cell)
    {
        return _battle.CellToWorld(cell);
    }

    public Vector2Int WorldToCell(Vector2 position)
    {
        return _battle.WorldToCell(position);
    }

    public Character GetOccupant(Vector2Int cell)
    {
        return _battle.GetOccupant(cell);
    }

    public void RefreshCell()
    {
        _battle.RefreshCell(this);
    }

    public TileBase GetTile(Vector2Int cell)
    {
        return _battle.GetTile(cell);
    }

    public void RecordMoveWith(Character other)
    {
        _battle.Record(this, other);
    }

    public void RecordMove()
    {
        _battle.Record(this);
    }

    public CharacterState GetLastRecordedState()
    {
        return _battle.GetLastRecordedState(this).State;
    }

    public Vector2 WorldToScreen(Vector2 worldPosition)
    {
        return _battle.WorldToScreen(worldPosition);
    }
}
