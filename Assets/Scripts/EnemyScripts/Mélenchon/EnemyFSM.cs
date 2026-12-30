using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyFSM : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;

    [Header("Detection Settings")]
    public float detectionRange = 10f;
    public float loseInterestRange = 14f;

    [Header("Wander Settings")]
    public float wanderRadius = 8f;
    public float wanderWaitTime = 2f;

    public EnemyBaseState currentState;
    public WanderState wanderState;
    public ChaseState chaseState;
    public bool isAlerted;
    private EnemyHP hp;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        hp = GetComponent<EnemyHP>();
        wanderState = new WanderState(this);
        chaseState = new ChaseState(this);
    }

    private void OnEnable()
    {
        hp.OnDamaged += OnDamage;
    }

    private void OnDisable()
    {
        hp.OnDamaged -= OnDamage;
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        SwitchState(wanderState);
    }

    private void Update()
    {
        currentState?.UpdateState();
    }

    public void SwitchState(EnemyBaseState newState)
    {
        currentState?.ExitState();
        currentState = newState;
        currentState.EnterState();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseInterestRange);
    }

    private void OnDamage(float ignorethis, IDamager ignorethisaswell)
    {
        isAlerted = true;
        if (currentState is not ChaseState) SwitchState(chaseState);
    }
}