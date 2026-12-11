using UnityEngine;

public class PlayerMinimapPointer : MonoBehaviour
{
    [SerializeField] private GameObject _cornerTick;
    private Player _player;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();
        _player.ActiveCharacterChanged += OnActiveCharacterChanged;
        RefreshScale();
    }

    private void OnDestroy()
    {
        _player.ActiveCharacterChanged -= OnActiveCharacterChanged;
    }

    private void OnActiveCharacterChanged()
    {
        RefreshScale();
    }

    public void SetDirection(Vector2 direction)
    {
        transform.up = direction;

        bool isCardinal = Mathf.Approximately(direction.x, 0) || Mathf.Approximately(direction.y, 0);
        _cornerTick.SetActive(!isCardinal);
    }

    private void RefreshScale()
    {
        if (_player.ActiveCharacter)
        {
            float scale = 1f / _player.ActiveCharacter.InteractionRange;
            transform.localScale = new(scale, 1, 1);
        }
    }
}