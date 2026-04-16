public class MinionDeadState : MinionStateBase
{
    public MinionDeadState(AIController ai, IStateMachine fsm)
        : base(ai, fsm, ai.Target) { }

    public override void Enter()
    {
        ai.SetMoveDirection(UnityEngine.Vector2.zero);
    }

    public override void Execute() { }
}
