public class MinionChaseState : MinionStateBase
{
    private readonly float detectRange;
    private readonly float attackRange;

    public MinionChaseState(AIController ai, IStateMachine fsm,
        float detectRange, float attackRange) : base(ai, fsm, ai.Target)
    {
        this.detectRange = detectRange;
        this.attackRange = attackRange;
    }

    public override void Execute()
    {
        float dist = DistanceToTarget();

        if (dist > detectRange)
        {
            fsm.ChangeState(new MinionIdleState(ai, fsm, detectRange, attackRange));
            return;
        }

        if (dist <= attackRange)
        {
            fsm.ChangeState(new MinionAttackState(ai, fsm, detectRange, attackRange));
            return;
        }

        ai.SetMoveDirection(DirectionToTarget());
        ai.SetAimDirection(DirectionToTarget());
    }

    public override void Exit()
    {
        ai.SetMoveDirection(UnityEngine.Vector2.zero);
    }
}
