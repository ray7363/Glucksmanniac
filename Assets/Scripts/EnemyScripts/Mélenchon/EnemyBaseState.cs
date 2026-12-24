public abstract class EnemyBaseState
{
    protected EnemyFSM enemy;

    public EnemyBaseState(EnemyFSM enemy)
    {
        this.enemy = enemy;
    }

    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
}