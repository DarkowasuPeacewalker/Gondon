using System.Collections;
using UnityEngine;

namespace PrimitiveKnight.Gameplay
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        [SerializeField] private float attackRadius = 1f;
        [SerializeField] private float attackCooldown = 0.25f;
        [SerializeField] private LayerMask targetMask;

        private bool _canAttack = true;
        private SpriteRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J))
            {
                TryAttack();
            }
        }

        private void TryAttack()
        {
            if (!_canAttack)
            {
                return;
            }

            var direction = _renderer != null && _renderer.flipX ? Vector2.left : Vector2.right;
            var center = (Vector2)transform.position + direction * attackRadius * 0.75f;

            var hits = Physics2D.OverlapCircleAll(center, attackRadius, targetMask.value == 0 ? ~0 : targetMask);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<Health>(out var health) && hit.gameObject != gameObject)
                {
                    health.TakeDamage(damage);
                }
            }

            StartCoroutine(AttackCooldownRoutine());
        }

        private IEnumerator AttackCooldownRoutine()
        {
            _canAttack = false;
            yield return new WaitForSeconds(attackCooldown);
            _canAttack = true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + Vector3.right * attackRadius * 0.75f, attackRadius);
            Gizmos.DrawWireSphere(transform.position + Vector3.left * attackRadius * 0.75f, attackRadius);
        }
    }
}
