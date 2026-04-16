using UnityEngine;

public abstract class MinionStateBase : IState
{
    protected readonly IController controller;
    protected readonly IStateMachine fsm;
    protected readonly AIController ai; // 명령 메서드용 (SetMoveDirection 등)
    protected readonly Transform self;
    protected readonly Transform target;

    protected MinionStateBase(AIController ai, IStateMachine fsm, Transform target)
    {
        this.ai = ai;
        this.controller = ai;
        this.fsm = fsm;
        this.self = ai.transform;
        this.target = target;
    }

    public virtual void Enter() { }
    public abstract void Execute();
    public virtual void Exit() { }

    protected float DistanceToTarget()
    {
        if (target == null) return float.MaxValue;
        Vector3 dir = target.position - self.position;
        dir.y = 0f;
        return dir.magnitude;
    }

    protected Vector2 DirectionToTarget()
    {
        if (target == null) return Vector2.zero;
        Vector3 dir = target.position - self.position;
        dir.y = 0f;
        return new Vector2(dir.x, dir.z).normalized;
    }
}
