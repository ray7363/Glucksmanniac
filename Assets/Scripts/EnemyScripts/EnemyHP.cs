using System;
using UnityEngine;

public class EnemyHP : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth;
    private float currentHealth;
    
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;
    public event Action<float, IDamager> OnDamaged;
    public event Action OnEnemyDeath;
    public static event Action<EnemyHP> OnAnyEnemyDeath;
    public static event Action<Transform> OnAnyEnemyDamaged;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, IDamager damager)
    {
        if (IsDead) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        OnDamaged?.Invoke(damage, damager);
        OnAnyEnemyDamaged?.Invoke(transform);

        if (IsDead)
        {
            Die();
        }
    }

    private void Die()
    {
        OnEnemyDeath?.Invoke();
        OnAnyEnemyDeath?.Invoke(this);
        Destroy(gameObject);
    }
}