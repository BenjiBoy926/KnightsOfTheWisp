using UnityEngine;

public class PlayerMinimapPointer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _cornerTick;

    public void SetDirection(Vector2 direction)
    {
        transform.up = direction;

        bool isCardinal = Mathf.Approximately(direction.x, 0) || Mathf.Approximately(direction.y, 0);
        _cornerTick.enabled = !isCardinal;
    }

    public void SetScale(float scale)
    {
        transform.localScale = new(scale, 1, 1);
    }
}