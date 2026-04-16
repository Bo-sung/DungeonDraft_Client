using UnityEngine;

public class MinionDoAttackState : MinionStateBase
{
    private readonly float detectRange;
    private readonly float attackRange;
    private readonly float attackCooldown;
    private readonly float skillCooldown;
    private readonly float skillTimer;
    private readonly float attackDuration;

    private float timer;

    public MinionDoAttackState(AIController ai, IStateMachine fsm,
        float detectRange, float attackRange,
        float attackCooldown, float skillCooldown, float skillTimer,
        float attackDuration = 0.4f) : base(ai, fsm, ai.Target)
    {
        this.detectRange = detectRange;
        this.attackRange = attackRange;
        this.attackCooldown = attackCooldown;
        this.skillCooldown = skillCooldown;
        this.skillTimer = skillTimer;
        this.attackDuration = attackDuration;
    }

    public override void Enter()
    {
        timer = 0f;
        ai.SetMoveDirection(Vector2.zero);
        ai.TriggerAttackPrimary();
    }

    public override void Execute()
    {
        timer += Time.deltaTime;
        if (timer >= attackDuration)
        {
            fsm.ChangeState(new MinionAttackState(
                ai, fsm, detectRange, attackRange,
                attackCooldown, skillCooldown));
        }
    }
}
