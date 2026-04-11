using UnityEngine;

namespace PrimitiveKnight.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Health))]
    public class EnemyPatrol : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 1.8f;
        [SerializeField] private float patrolDistance = 3f;
        [SerializeField] private int touchDamage = 1;

        private Vector2 _startPos;
        private Rigidbody2D _rb;
        private Health _health;
        private float _direction = 1f;

        private void Awake()
        {
            _startPos = transform.position;
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<Health>();
            _health.Died += OnDied;
        }

        public void SetPatrol(float distance, float speed)
        {
            patrolDistance = distance;
            moveSpeed = speed;
        }

        private void FixedUpdate()
        {
            if (_health.IsDead)
            {
                return;
            }

            _rb.velocity = new Vector2(_direction * moveSpeed, _rb.velocity.y);
            var offset = transform.position.x - _startPos.x;

            if (Mathf.Abs(offset) >= patrolDistance * 0.5f)
            {
                _direction *= -1f;
                var sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.flipX = _direction < 0f;
                }
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.TryGetComponent<Health>(out var health) && collision.collider.CompareTag("Player"))
            {
                health.TakeDamage(touchDamage);
            }
        }

        private void OnDied(Health _)
        {
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.Died -= OnDied;
            }
        }
    }
}
