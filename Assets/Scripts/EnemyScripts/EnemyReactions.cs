using UnityEngine;

[RequireComponent(typeof(EnemyHP))]
public class EnemyReactions : MonoBehaviour
{
    private EnemyHP enemyHP;
    private Rigidbody rb;
    private MeshRenderer mr;

    private float damageTimer;
    
    private void Awake()
    {
        enemyHP = GetComponent<EnemyHP>();
        rb = GetComponent<Rigidbody>();
        mr = GetComponentInChildren<MeshRenderer>();
    }

    private void Update()
    {
        if (mr.material.color == Color.red && damageTimer < 0.3f)
        {
            damageTimer += Time.deltaTime;
        }
        else if (mr.material.color == Color.red && damageTimer >= 0.3f)
        {
            mr.material.color = Color.white;
            damageTimer = 0;
        }
    }
    
    private void OnEnable()
    {
        enemyHP.OnDamaged += HandleDamaged;
        enemyHP.OnEnemyDeath += HandleDeath;
    }

    private void OnDisable()
    {
        enemyHP.OnDamaged -= HandleDamaged;
        enemyHP.OnEnemyDeath -= HandleDeath;
    }

    private void HandleDamaged(float damageAmount, IDamager damager)
    {
        // play hit sound, flash sprite red, or apply knockback in the future
        Debug.Log("Took " + damageAmount + " damage");
        mr.material.color = Color.red;
        
        if (damager != null && rb != null)
        {
            Vector3 knockbackDir = (transform.position - damager.SourceTransform.position).normalized;
            rb.AddForce(knockbackDir * 5f, ForceMode.Impulse);
        }
    }

    private void HandleDeath()
    {
        // spawn loot, play death VFX, or award score before EnemyHP destroys the object in the future
        Debug.Log("Mélenchon died");
    }
}