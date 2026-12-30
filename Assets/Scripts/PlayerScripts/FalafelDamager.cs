using UnityEngine;

public class FalafelDamager : MonoBehaviour, IDamager
{
    [SerializeField] private float damage = 20f;
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifetime = 3f;

    private Rigidbody rb;

    public float Damage { get => damage; set => damage = value; }
    public float KnockbackForce => knockbackForce;
    public Transform SourceTransform => transform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector3 direction)
    {
        transform.forward = direction;
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) return;

        if (other.TryGetComponent<EnemyHP>(out var target))
        {
            target.TakeDamage(damage, this);
            target.Knockback(SourceTransform, KnockbackForce);
            if (damage < 30f) Destroy(gameObject);
        }

        if (!other.isTrigger && Damage < 30f)
        {
            Destroy(gameObject);
        }
    }
}