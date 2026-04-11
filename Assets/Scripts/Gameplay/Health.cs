using System;
using UnityEngine;

namespace PrimitiveKnight.Gameplay
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 3;
        [SerializeField] private int currentHealth;

        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsDead => currentHealth <= 0;

        public event Action<Health> Damaged;
        public event Action<Health> Died;

        private void Awake()
        {
            if (currentHealth <= 0)
            {
                currentHealth = maxHealth;
            }
        }

        public void SetMaxHealth(int newMax)
        {
            maxHealth = Mathf.Max(1, newMax);
            currentHealth = maxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (IsDead)
            {
                return;
            }

            currentHealth = Mathf.Max(0, currentHealth - Mathf.Max(1, amount));
            Damaged?.Invoke(this);

            if (currentHealth == 0)
            {
                Died?.Invoke(this);
            }
        }
    }
}
