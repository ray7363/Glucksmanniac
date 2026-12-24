using System;
using UnityEngine;

public class GlucksmannHP : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float invulnerabilityDuration = 0.5f;

    private float currentHealth;
    private float nextDamageTime;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0f;

    public event Action<float, IDamager> OnDamaged;
    public event Action OnDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, IDamager damager)
    {
        if (IsDead) return;
        if (Time.time < nextDamageTime) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        nextDamageTime = Time.time + invulnerabilityDuration;

        OnDamaged?.Invoke(damage, damager);

        if (IsDead)
        {
            Die();
        }
    }

    private void Die()
    {
        OnDeath?.Invoke();
    }
}