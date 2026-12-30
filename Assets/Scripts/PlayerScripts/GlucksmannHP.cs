using System;
using UnityEngine;
using UnityEngine.UI;

public class GlucksmannHP : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float invulnerabilityDuration = 0.5f;
    [SerializeField] private Image hpImage;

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
        UpdateHPImage();
        
        OnDamaged?.Invoke(damage, damager);

        if (IsDead)
        {
            Die();
        }
    }

    private void UpdateHPImage()
    {
        hpImage.fillAmount = Mathf.Clamp01(currentHealth / MaxHealth);
    }
    
    private void Die()
    {
        OnDeath?.Invoke();
    }
}