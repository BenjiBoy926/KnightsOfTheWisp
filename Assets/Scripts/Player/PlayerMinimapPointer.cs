using UnityEngine;

public class PlayerMinimapPointer : MonoBehaviour
{
    private SpriteRenderer _coloredRenderer;

    private void Awake()
    {
        _coloredRenderer = GetComponentInChildren<SpriteRenderer>(true);
    }

    public void SetColor(Color color)
    {
        _coloredRenderer.color = color;
    }

    public void SetDirection(Vector2 direction)
    {
        transform.up = direction;
    }

    public void SetScale(float scale)
    {
        transform.localScale = new(scale, 1, 1);
    }
}