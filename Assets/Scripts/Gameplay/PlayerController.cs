using UnityEngine;

namespace PrimitiveKnight.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 7f;
        [SerializeField] private float jumpVelocity = 12f;

        private Rigidbody2D _rb;
        private BoxCollider2D _collider;
        private SpriteRenderer _renderer;
        private float _horizontal;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<BoxCollider2D>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            _horizontal = Input.GetAxisRaw("Horizontal");

            if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            {
                _rb.velocity = new Vector2(_rb.velocity.x, jumpVelocity);
            }

            if (_horizontal != 0 && _renderer != null)
            {
                _renderer.flipX = _horizontal < 0;
            }
        }

        private void FixedUpdate()
        {
            _rb.velocity = new Vector2(_horizontal * moveSpeed, _rb.velocity.y);
        }

        private bool IsGrounded()
        {
            var bounds = _collider.bounds;
            var origin = new Vector2(bounds.center.x, bounds.min.y - 0.02f);
            var hit = Physics2D.BoxCast(origin, new Vector2(bounds.size.x * 0.9f, 0.05f), 0f, Vector2.down, 0.01f);
            return hit.collider != null;
        }
    }
}
