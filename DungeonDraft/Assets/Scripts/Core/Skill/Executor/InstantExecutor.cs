public abstract class InstantExecutor : SkillExecutor
{
    public override void OnPressed(SkillContext ctx, SkillData data, int tier)
    {
        Execute(ctx, data, tier);
    }

    protected abstract void Execute(SkillContext ctx, SkillData data, int tier);
}
