using UnityEngine;
using UnityEngine.AI;

public class WanderState : EnemyBaseState
{
    private float waitTimer;

    public WanderState(EnemyFSM enemy) : base(enemy) { }

    public override void EnterState()
    {
        waitTimer = 0f;
        SetNewWanderDestination();
    }

    public override void UpdateState()
    {
        if (enemy.player != null)
        {
            float distance = Vector3.Distance(enemy.transform.position, enemy.player.position);
            if (distance <= enemy.detectionRange)
            {
                enemy.SwitchState(enemy.chaseState);
                return;
            }
        }

        if (!enemy.agent.pathPending && enemy.agent.remainingDistance <= enemy.agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= enemy.wanderWaitTime)
            {
                SetNewWanderDestination();
                waitTimer = 0f;
            }
        }
    }

    public override void ExitState() { }

    private void SetNewWanderDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * enemy.wanderRadius;
        randomDirection += enemy.transform.position;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, enemy.wanderRadius, NavMesh.AllAreas))
        {
            enemy.agent.SetDestination(hit.position);
        }
    }
}