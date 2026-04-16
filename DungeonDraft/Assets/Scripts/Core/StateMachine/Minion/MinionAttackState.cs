using UnityEngine;

public class MinionAttackState : MinionStateBase
{
    private readonly float detectRange;
    private readonly float attackRange;
    private readonly float attackCooldown;
    private readonly float skillCooldown;

    private float attackTimer;
    private float skillTimer;

    public MinionAttackState(AIController ai, IStateMachine fsm,
        float detectRange, float attackRange,
        float attackCooldown = 1.5f, float skillCooldown = 5f) : base(ai, fsm, ai.Target)
    {
        this.detectRange = detectRange;
        this.attackRange = attackRange;
        this.attackCooldown = attackCooldown;
        this.skillCooldown = skillCooldown;
    }

    public override void Enter()
    {
        attackTimer = attackCooldown;
        skillTimer = 0f;
        ai.SetMoveDirection(Vector2.zero);
    }

    public override void Execute()
    {
        float dist = DistanceToTarget();

        if (dist > attackRange)
        {
            fsm.ChangeState(new MinionChaseState(ai, fsm, detectRange, attackRange));
            return;
        }

        ai.SetAimDirection(DirectionToTarget());

        attackTimer += Time.deltaTime;
        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;
            fsm.ChangeState(new MinionDoAttackState(
                ai, fsm, detectRange, attackRange,
                attackCooldown, skillCooldown, skillTimer));
            return;
        }

        skillTimer += Time.deltaTime;
        if (skillTimer >= skillCooldown)
        {
            fsm.ChangeState(new MinionSkillState(
                ai, fsm, detectRange, attackRange,
                attackCooldown, attackTimer));
            return;
        }
    }
}
