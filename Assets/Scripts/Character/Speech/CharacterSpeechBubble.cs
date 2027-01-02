using DG.Tweening;
using System.Collections;
using TMPro;
using TMPro.EditorUtilities;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class CharacterSpeechBubble : MonoBehaviour
{
    [SerializeField] private TMP_Text _name;
    [SerializeField] private Transform _anchor;
    [SerializeField] private RectTransform _pointer;
    [SerializeField] private float _timeBetweenCharacters = 0.05f;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _repositionDuration = 0.1f;
    [SerializeField] private float _minWidth = 100;
    private RectTransform _rectTransform;
    private CharacterSpeechBodyText _body;
    private Vector2 _textPadding;
    private ContinueMarker _continueMarker;
    private Character _character;
    private Canvas _canvas;
    private TweenCallback _disableAction;
    private string _fullText;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _body = GetComponentInChildren<CharacterSpeechBodyText>();
        _continueMarker = GetComponentInChildren<ContinueMarker>(true);
        _character = GetComponentInParent<Character>();
        _canvas = GetComponentInParent<Canvas>();
        _name.text = _character.Name;
        _disableAction = () => gameObject.SetActive(false);

        _textPadding = _rectTransform.sizeDelta - _body.Size;

        transform.localScale = Vector3.zero;
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        Fullscreen.Changed += Reposition;
    }

    private void OnDisable()
    {
        Fullscreen.Changed -= Reposition;
    }

    private void Update()
    {
        Reposition();
    }

    public IEnumerator GetDisplaySequence(string text)
    {
        _fullText = text;
        gameObject.SetActive(true);

        transform.DOKill();
        Resize();
        Reposition();
        transform.DOScale(1, _repositionDuration);

        yield return ScrollText();
        yield return _continueMarker.Wait();

        transform.DOKill();
        transform.DOScale(0, _repositionDuration).OnComplete(_disableAction);
    }

    private void Resize()
    {
        _body.Resize(_fullText);

        Vector2 mySize = _body.Size + _textPadding;
        mySize.x = Mathf.Max(mySize.x, _minWidth);
        _rectTransform.DOSizeDelta(mySize, _repositionDuration);
    }

    private void Reposition()
    {
        Vector2 pivot = CalculatePivot();
        _rectTransform.pivot = pivot;
        _rectTransform.anchoredPosition = CalculateTargetAnchoredPosition(pivot);

        _pointer.anchorMin = _pointer.anchorMax = pivot;
        _pointer.anchoredPosition = Vector2.zero;
        _pointer.up = 2 * pivot - Vector2.one;
    }

    private IEnumerator ScrollText()
    {
        _body.Clear();
        _audioSource.Play();

        _continueMarker.Listen();
        for (int i = 0; i < _fullText.Length && !_continueMarker.Continue; i++)
        {
            char c = _fullText[i];
            _body.Append(c);
            yield return YieldOneCharacter();
        }
        _audioSource.Stop();

        if (_continueMarker.Continue)
        {
            _body.SetText(_fullText);
        }
    }

    private IEnumerator YieldOneCharacter()
    {
        float startTime = Time.time;
        float elapsedTime = 0f;
        while (elapsedTime < _timeBetweenCharacters)
        {
            if (_continueMarker.Continue)
            {
                break;
            }
            yield return null;
            elapsedTime = Time.time - startTime;
        }
    }

    private Vector2 CalculatePivot()
    {
        Vector2 worldTargetPosition = _character.Position;

        // NOTE: add a step to convert screen to canvas
        Vector2 screenTargetPosition = _character.WorldToScreen(worldTargetPosition);
        Vector2 canvasCenter = _canvas.pixelRect.center;
        Vector2 targetToCenter = screenTargetPosition - canvasCenter;
        Vector2 targetToCenterSign = new(Mathf.Sign(targetToCenter.x), Mathf.Sign(targetToCenter.y));
        return (targetToCenterSign + Vector2.one) / 2f;
    }

    private Vector2 CalculateTargetAnchoredPosition(Vector2 pivot)
    {
        Vector2 targetLocalPosition = _anchor.localPosition;
        if (Mathf.Approximately(pivot.x, 1))
        {
            targetLocalPosition.x *= -1;
        }
        Vector2 targetWorldPosition = _anchor.parent.TransformPoint(targetLocalPosition);

        // NOTE: add a step to convert screen to canvas
        return _character.WorldToScreen(targetWorldPosition);
    }
}