using Hellmade.Sound;
using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerActionTimer))]
[RequireComponent(typeof(RangeWarningSystem))]
public class Player : MonoBehaviour
{
    public event Action IsInputAllowedChanged = delegate { };
    public event Action PositionChanged = delegate { };
    public event Action CurrentCellChanged = delegate { };
    public event Action CharacterAtCurrentCellChanged = delegate { };
    public event Action HoveredCharacterChanged = delegate { };
    public event Action ActiveCharacterChanged = delegate { };

    public Character CharacterAtCurrentCell => _characterAtCurrentCell;
    public Character HoveredCharacter => _hoveredCharacter;
    public Character ActiveCharacter => _activeCharacter;
    public Faction Faction => _faction;
    public Transform CommanderTransform => _faction.CommanderTransform;
    public Vector3 CommanderPosition => _faction.CommanderPosition;
    public bool IsInputAllowed => _isInputAllowed;
    public HashSet<Character> AllCharacters => _battle.AllCharacters;
    public Vector2 CameraPosition
    {
        get => _battle.CameraPosition;
        set => _battle.CameraPosition = value;
    }
    public Vector2 CursorPosition => _cursor.Position;
    public HashSet<Vector2Int> InteractionStayableCells => _interactionStayableCells;
    public Vector2 CellSize => _battle.CellSize;

    [SerializeField] private Faction _faction;
    [SerializeField] private AudioSource _cellHoverAudio;
    [SerializeField] private AudioClip _moveStartClip;
    [SerializeField] private CharacterDetailPanel _detailPanel;
    [SerializeField] private CharacterDetailPanel _previewDetailPanel;

    private Battle _battle;
    private PlayerCursor _cursor;
    private PlayerGridReticle _gridReticle;
    private PlayerActionTimer _actionTimer;
    private RangeWarningSystem _rangeWarning;
    private PlayerMinimap _minimap;

    private Character _characterAtCurrentCell;
    private Character _hoveredCharacter;
    private Character _activeCharacter;
    private Vector2Int _currentCell;
    private readonly HashSet<Vector2Int> _interactionStayableCells = new();
    private bool _isInputAllowed = false;

    private void Awake()
    {
        _battle = GetComponentInParent<Battle>();
        _cursor = GetComponentInChildren<PlayerCursor>();
        _gridReticle = GetComponentInChildren<PlayerGridReticle>();
        _actionTimer = GetComponent<PlayerActionTimer>();
        _rangeWarning = GetComponent<RangeWarningSystem>();
        _minimap = GetComponentInChildren<PlayerMinimap>(true);
    }

    private void Start()
    {
        _detailPanel.HideImmediately();
        _previewDetailPanel.HideImmediately();
    }

    private void Update()
    {
        RefreshIsInputAllowed();
    }
    
    public Vector2 CellToWorld(Vector2Int cell)
    {
        return _battle.CellToWorld(cell);
    }

    public void OverrideCursor(PlayerCursor.Mode mode)
    {
        _cursor.Override(mode);
    }

    public void ClearCursorOverride()
    {
        _cursor.ClearOverride();
    }

    public void HideGridReticle()
    {
        _gridReticle.gameObject.SetActive(false);
    }

    public void BeginEndTurn()
    {
        _actionTimer.BeginEndTurn();
    }

    public void CancelEndTurn()
    {
        _actionTimer.CancelEndTurn();
    }

    public void BeginUndo()
    {
        _actionTimer.BeginUndo();
    }

    public void CancelUndo()
    {
        _actionTimer.CancelUndo();
    }

    public void BeginRedo()
    {
        _actionTimer.BeginRedo();
    }

    public void CancelRedo()
    {
        _actionTimer.CancelRedo();
    }

    public void IncludeInView()
    {
        _battle.IncludeInView(_cursor.Position);
    }

    public Vector2 GetCameraShoveDirection()
    {
        return _battle.GetCameraShoveDirection(_cursor.Position);
    }

    public void ChangeZoom(float zoom)
    {
        _battle.ChangeZoom(zoom);
    }

    public void ZoomIn()
    {
        _battle.ZoomIn();
    }

    public void ZoomOut()
    {
        _battle.ZoomOut();
    }

    public void SlidePosition(Vector2 offset)
    {
        Vector2 Position = _cursor.Position;
        SetPosition(Position + offset);
    }

    public void SetScreenPosition(Vector2 screenPosition)
    {
        if (_battle.IsCameraGrabbed)
        {
            _battle.UpdateCameraGrab(screenPosition);
        }
        else
        {
            Vector2 worldPosition = _battle.ScreenToWorld(screenPosition);
            SetPosition(worldPosition);
        }
    }

    public void SetPosition(Vector2 newPosition)
    {
        if (_activeCharacter)
        {
            newPosition = _activeCharacter.ClampToCells(newPosition, _activeCharacter.SelectableCells);
        }
        else
        {
            newPosition = _battle.ClampToField(newPosition);
        }
        _cursor.Position = newPosition;

        SetCurrentCell(newPosition);
        SetActiveCharacterPosition(newPosition);
        CancelEndTurn();
        PositionChanged.Invoke();
    }

    public void Grab()
    {
        if (CanMoveCharacter(_characterAtCurrentCell))
        {
            SetActiveCharacter(_characterAtCurrentCell);
            EazySoundManager.PlaySound(_moveStartClip);
        }
        else
        {
            _battle.GrabCamera(_cursor.Position);
        }
        if (!_characterAtCurrentCell)
        {
            _cursor.Burst();
        }
    }

    public Coroutine Release()
    {
        if (_activeCharacter)
        {
            return FinishMove();
        }
        else
        {
            _battle.ReleaseCamera();
            return null;
        }
    }

    private Coroutine FinishMove()
    {
        if (!_activeCharacter) 
            return null;

        bool shouldConfirm = _activeCharacter.CouldStayInCell(_activeCharacter.CurrentCell);
        if (shouldConfirm)
        {
            return ConfirmMove();
        }
        else
        {
            return CancelMove();
        }
    }

    private Coroutine ConfirmMove()
    {
        if (!_activeCharacter)
            return null;

        Coroutine routine;
        if (!IsTargettingOtherCharacter())
        {
            routine = _activeCharacter.Defend();
        }
        else if (_characterAtCurrentCell.Faction == _activeCharacter.Faction)
        {
            routine = _activeCharacter.Heal(_characterAtCurrentCell);
        }
        else
        {
            routine =_activeCharacter.Attack(_characterAtCurrentCell);
        }
        Deselect();
        return routine;
    }

    public Coroutine CancelMove()
    {
        if (!_activeCharacter)
            return null;

        Coroutine routine = _activeCharacter.Cancel();
        Deselect();
        return routine;
    }

    private void Deselect()
    {
        ClearPreview();
        SetHoveredCharacter(null);
        SetActiveCharacter(null);
    }

    private void SetActiveCharacterPosition(Vector2 newPosition)
    {
        if (!_activeCharacter)
            return;

        if (IsTargettingOtherCharacter())
        {
            Vector2Int cell = SelectInteractionStayableCell(newPosition);
            _activeCharacter.Position = _battle.CellToWorld(cell);
            _activeCharacter.RefreshCell();

            InteractionPivot pivot = InteractionPivot.Calculate(_activeCharacter, _characterAtCurrentCell);
            _activeCharacter.Position = pivot.Interactor;

            _activeCharacter.LookAtHorizontal(_characterAtCurrentCell);
        }
        else
        {
            _activeCharacter.LookAtHorizontal(newPosition);
            _activeCharacter.Position = _activeCharacter.ClampToCells(newPosition, _activeCharacter.StayableCells);
            _activeCharacter.RefreshCell();
        }
    }

    private Vector2Int SelectInteractionStayableCell(Vector2 position)
    {
        Vector2 targetCellCenter = _characterAtCurrentCell.CurrentCellCenter;
        Vector2 cursorToTarget = targetCellCenter - position;

        Vector2Int closestCell = _activeCharacter.CurrentCell;
        float smallestAngle = float.MaxValue;

        foreach (var cell in _interactionStayableCells)
        {
            Vector2 cellToTarget = targetCellCenter - _battle.CellToWorld(cell);
            float angle = Vector2.Angle(cursorToTarget, cellToTarget);
            if (angle < smallestAngle)
            {
                smallestAngle = angle;
                closestCell = cell;
            }
        }
        return closestCell;
    }

    private void SetCurrentCell(Vector2 position)
    {
        if (IsTargettingOtherCharacter() && _minimap.Contains(position))
            return;

        SetCurrentCell(_battle.WorldToCell(position));
    }

    private void SetCurrentCell(Vector2Int cell)
    {
        if (_currentCell == cell) return;

        _currentCell = cell;
        SetCharacterAtCurrentCell(_battle.GetOccupant(_currentCell));

        Vector2 worldPosition = _battle.CellToWorld(_currentCell);
        _gridReticle.MoveToPosition(worldPosition);
        if (_isInputAllowed)
        {
            _cellHoverAudio.Play();
        }
        RefreshHoveredCharacter();
        RefreshMovePreview();
        CurrentCellChanged.Invoke();
    }

    private void SetCharacterAtCurrentCell(Character character)
    {
        if (character == _characterAtCurrentCell) 
            return;

        _characterAtCurrentCell = character;
        if (IsTargettingOtherCharacter())
        {
            _activeCharacter.GetInteractionStayableCells(_characterAtCurrentCell, _interactionStayableCells);
        }
        CharacterAtCurrentCellChanged.Invoke();
    }

    private void RefreshHoveredCharacter()
    {
        if (!_activeCharacter && _isInputAllowed)
        {
            SetHoveredCharacter(_characterAtCurrentCell);
        }
    }

    private void SetHoveredCharacter(Character hoveredCharacter)
    {
        if (hoveredCharacter == _hoveredCharacter) 
            return;

        _hoveredCharacter = hoveredCharacter;
        if (_hoveredCharacter)
        {
            _hoveredCharacter.RefreshRange();
        }
        RefreshWarningSystem();
        RefreshDetailPanel();
        HoveredCharacterChanged.Invoke();
    }

    private void SetActiveCharacter(Character activeCharacter)
    {
        if (activeCharacter == _activeCharacter) return;
        _activeCharacter = activeCharacter;
        RefreshWarningSystem();
        RefreshDetailPanel();
        if (_activeCharacter)
        {
            SetHoveredCharacter(null);
            _activeCharacter.Position = _cursor.Position;
            _activeCharacter.SetIsRunning(true);
        }
        ActiveCharacterChanged.Invoke();
    }

    private void RefreshWarningSystem()
    {
        if (ShouldShowRangeWarnings(_hoveredCharacter))
        {
            _rangeWarning.SetTarget(_hoveredCharacter);
        }
        else if (ShouldShowRangeWarnings(_activeCharacter))
        {
            _rangeWarning.SetTarget(_activeCharacter);
        }
        else
        {
            _rangeWarning.SetTarget(null);
        }
    }

    private bool ShouldShowRangeWarnings(Character character)
    {
        return character && character.Faction == _faction;
    }

    private void RefreshDetailPanel()
    {
        if (_activeCharacter)
        {
            _detailPanel.Populate(_activeCharacter);
            _detailPanel.Show();
        }
        else if (_hoveredCharacter)
        {
            _detailPanel.Populate(_hoveredCharacter);
            _detailPanel.Show();
        }
    }

    private void RefreshMovePreview()
    {
        if (!_activeCharacter) 
            return;

        if (IsTargettingOtherCharacter())
        {
            _activeCharacter.PreviewInteraction(_characterAtCurrentCell);

            InteractionResult result = InteractionResult.Calculate(_activeCharacter, _characterAtCurrentCell);
            _detailPanel.Preview(result.Interactor);
            _previewDetailPanel.Populate(_characterAtCurrentCell);
            _previewDetailPanel.Preview(result.Target);
            _previewDetailPanel.Show();
        }
        else
        {
            ClearPreview();
        }
    }

    public bool IsTargettingOtherCharacter()
    {
        return _activeCharacter && _characterAtCurrentCell && _characterAtCurrentCell != _activeCharacter && _activeCharacter.IsReachable(_currentCell);
    }

    private void ClearPreview()
    {
        if (_activeCharacter)
        {
            _activeCharacter.ClearInteractionPreview();
        }
        _detailPanel.ClearPreview();
        _previewDetailPanel.Hide();
    }

    private bool CanMoveCharacter(Character character)
    {
        return character && character.IsAbleToMove && character.Faction == _faction;
    }

    private void RefreshIsInputAllowed()
    {
        SetIsInputAllowed(ShouldInputBeAllowed());
    }

    private bool ShouldInputBeAllowed()
    {
        return _battle.IsInProgress && 
            !_battle.IsTurnChangeAnimationPlaying && 
            !Character.IsAnyCharacterActing && 
            !BattleHistory.IsAnySequencePlaying && 
            _battle.CurrentFactionTurn == _faction &&
            !_battle.IsDialoguePlaying;
    }

    private void SetIsInputAllowed(bool isInputAllowed)
    {
        if (isInputAllowed == _isInputAllowed) 
            return;

        _isInputAllowed = isInputAllowed;
        if (isInputAllowed)
        {
            SetPosition(CursorPosition);
        }
        else
        {
            _detailPanel.Hide();
            Deselect();
        }
        IsInputAllowedChanged.Invoke();
    }
}
