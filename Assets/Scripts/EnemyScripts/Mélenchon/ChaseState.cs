using UnityEngine;

public class ChaseState : EnemyBaseState
{
    public ChaseState(EnemyFSM enemy) : base(enemy) { }

    public override void EnterState() { }

    public override void UpdateState()
    {
        if (enemy.player == null)
        {
            enemy.SwitchState(enemy.wanderState);
            return;
        }

        float distance = Vector3.Distance(enemy.transform.position, enemy.player.position);

        
        if (!enemy.isAlerted)
        {
            if (distance > enemy.loseInterestRange)
            {
                enemy.SwitchState(enemy.wanderState);
                return;
            }
        }

        enemy.agent.SetDestination(enemy.player.position);
    }

    public override void ExitState() { }
}