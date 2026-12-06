using UnityEngine;

public class PlayerMinimapPointer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _coloredRenderer;
    [SerializeField] private Transform _scaleTransform;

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
        _scaleTransform.localScale = new(scale, 1, 1);
    }
}