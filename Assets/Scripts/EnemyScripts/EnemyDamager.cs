using UnityEngine;

public class EnemyDamager : MonoBehaviour, IDamager
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float hitCooldown = 0.5f;

    private float nextHitTime;

    public float Damage => damage;
    public float KnockbackForce => knockbackForce;
    public Transform SourceTransform => transform;

    private void OnTriggerStay(Collider other)
    {
        if (Time.time < nextHitTime) return;
        if (!other.CompareTag("Player")) return;

        if (other.TryGetComponent<IDamageable>(out var target))
        {
            target.TakeDamage(damage, this);
            nextHitTime = Time.time + hitCooldown;
        }
    }
}