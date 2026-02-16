using UnityEngine;

public class BaseController : MonoBehaviour
{
    private protected SpriteRenderer _spriteRenderer;
    private protected Color _standardColor;

    private protected Vector2 _targetPosition;

    private protected void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _standardColor = _spriteRenderer.color;

        _targetPosition = transform.position;
    }

    private protected void Move()
    {
        if ((Vector2)transform.position != _targetPosition)
        {
            var step = LocalController.speed * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position, _targetPosition, step);
        }
    }
}
