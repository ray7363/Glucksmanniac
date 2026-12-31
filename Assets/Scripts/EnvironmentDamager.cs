using UnityEngine;

public class EnvironmentDamager : MonoBehaviour, IDamager
{
    [SerializeField] private float damage;
    public Transform SourceTransform => transform;
    
    public float Damage => damage;

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.TryGetComponent(out GlucksmannController glucksmann)) return;
        IDamageable glucksmannhp = collision.gameObject.GetComponent<IDamageable>();

        if (glucksmannhp != null)
        {
            glucksmannhp.TakeDamage(damage, this);
        }
    }
}
