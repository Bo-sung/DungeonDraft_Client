using UnityEngine;

public class MinionSkillState : MinionStateBase
{
    private readonly float detectRange;
    private readonly float attackRange;
    private readonly float attackCooldown;
    private readonly float attackTimer;
    private readonly float skillDuration;
    private readonly int skillSlot;

    private float timer;

    public MinionSkillState(AIController ai, IStateMachine fsm,
        float detectRange, float attackRange,
        float attackCooldown, float attackTimer,
        float skillDuration = 0.6f, int skillSlot = 0) : base(ai, fsm, ai.Target)
    {
        this.detectRange = detectRange;
        this.attackRange = attackRange;
        this.attackCooldown = attackCooldown;
        this.attackTimer = attackTimer;
        this.skillDuration = skillDuration;
        this.skillSlot = skillSlot;
    }

    public override void Enter()
    {
        timer = 0f;
        ai.SetMoveDirection(Vector2.zero);
        ai.TriggerSkill(skillSlot);
    }

    public override void Execute()
    {
        timer += Time.deltaTime;
        if (timer >= skillDuration)
        {
            fsm.ChangeState(new MinionAttackState(
                ai, fsm, detectRange, attackRange,
                attackCooldown, skillCooldown: 5f));
        }
    }
}
