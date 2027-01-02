using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class CharacterSpeechBubble : MonoBehaviour
{
    [SerializeField] private TMP_Text _name;
    [SerializeField] private Transform _anchor;
    [SerializeField] private RectTransform _pointer;

    [Space]
    [SerializeField] private float _timeBetweenCharacters = 0.05f;
    [SerializeField] private float _repositionDuration = 0.1f;
    [SerializeField] private float _minWidth = 100;

    [Space]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _pitchVariance = 0.1f;

    private RectTransform _rectTransform;
    private CharacterSpeechBodyText _body;
    private Vector2 _textPadding;
    private ContinueMarker _continueMarker;
    private Character _character;
    private Canvas _canvas;
    private RectTransform _canvasTransform;
    private TweenCallback _disableAction;
    private string _fullText;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _body = GetComponentInChildren<CharacterSpeechBodyText>();
        _continueMarker = GetComponentInChildren<ContinueMarker>(true);
        _character = GetComponentInParent<Character>();
        _canvas = GetComponentInParent<Canvas>();
        _canvasTransform = _canvas.transform as RectTransform;
        _name.text = _character.Name;
        _disableAction = () => gameObject.SetActive(false);

        _textPadding = _rectTransform.sizeDelta - _body.Size;

        transform.localScale = Vector3.zero;
        gameObject.SetActive(false);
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

        _continueMarker.Listen();
        for (int i = 0; i < _fullText.Length && !_continueMarker.Continue; i++)
        {
            char c = _fullText[i];
            _body.Append(c);
            _audioSource.pitch = 1 + Random.Range(-_pitchVariance, _pitchVariance);
            _audioSource.Play();
            yield return YieldOneCharacter();
        }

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
        Vector2 targetWorldPosition = _character.Position;
        Vector2 targetScreenPosition = _character.WorldToScreen(targetWorldPosition);
        Vector2 screenCenter = new Vector2(Screen.width, Screen.height) / 2f;
        Vector2 targetToCenter = targetScreenPosition - screenCenter;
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
        Vector2 targetScreenPosition = _character.WorldToScreen(targetWorldPosition);
        Vector2 targetCanvasPosition = ScreenToCanvas(targetScreenPosition);

        Rect rect = _canvasTransform.rect;
        targetCanvasPosition.x = Mathf.Clamp(targetCanvasPosition.x, rect.xMin, rect.xMax);
        targetCanvasPosition.y = Mathf.Clamp(targetCanvasPosition.y, rect.yMin, rect.yMax);
        return targetCanvasPosition;
    }

    private Vector2 ScreenToCanvas(Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasTransform, screenPoint, _canvas.worldCamera, out Vector2 localPoint);
        return localPoint;
    }
}