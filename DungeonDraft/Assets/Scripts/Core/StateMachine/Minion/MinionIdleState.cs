public class MinionIdleState : MinionStateBase
{
    private readonly float detectRange;
    private readonly float attackRange;

    public MinionIdleState(AIController ai, IStateMachine fsm,
        float detectRange, float attackRange) : base(ai, fsm, ai.Target)
    {
        this.detectRange = detectRange;
        this.attackRange = attackRange;
    }

    public override void Enter()
    {
        ai.SetMoveDirection(UnityEngine.Vector2.zero);
    }

    public override void Execute()
    {
        if (DistanceToTarget() <= detectRange)
            fsm.ChangeState(new MinionChaseState(ai, fsm, detectRange, attackRange));
    }
}
