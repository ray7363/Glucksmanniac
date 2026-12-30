using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHP : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth;
    private float currentHealth;
    private NavMeshAgent claude;
    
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
        claude = GetComponent<NavMeshAgent>();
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
    
    
    public void Knockback(Transform sourceTransform, float knockbackForce)
    {
        Vector3 direction = (transform.position - sourceTransform.position).normalized;
        claude.Move(direction * knockbackForce * Time.deltaTime);
    }
}