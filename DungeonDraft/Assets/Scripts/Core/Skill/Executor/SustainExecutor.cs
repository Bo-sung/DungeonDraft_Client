public abstract class SustainExecutor : SkillExecutor
{
    private bool isActive;

    public override void OnPressed(SkillContext ctx, SkillData data, int tier)
    {
        isActive = true;
        OnStart(ctx, data, tier);
    }

    public override void OnHeld(SkillContext ctx, SkillData data, int tier, float holdTime)
    {
        if (!isActive) return;

        // 초당 마나 소모
        float manaPerSec = data.GetFloat("manaPerSecond", 5f);
        // 마나 소모는 SkillComponent에서 처리

        OnSustain(ctx, data, tier, holdTime);
    }

    public override void OnReleased(SkillContext ctx, SkillData data, int tier, float holdTime)
    {
        if (!isActive) return;
        isActive = false;
        OnEnd(ctx, data, tier);
    }

    public bool IsActive => isActive;

    protected virtual void OnStart(SkillContext ctx, SkillData data, int tier) { }
    protected virtual void OnSustain(SkillContext ctx, SkillData data, int tier, float holdTime) { }
    protected virtual void OnEnd(SkillContext ctx, SkillData data, int tier) { }
}
