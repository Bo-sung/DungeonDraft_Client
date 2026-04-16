public abstract class SkillExecutor
{
    public abstract void OnPressed(SkillContext ctx, SkillData data, int tier);
    public virtual void OnHeld(SkillContext ctx, SkillData data, int tier, float holdTime) { }
    public virtual void OnReleased(SkillContext ctx, SkillData data, int tier, float holdTime) { }

    // 패시브 전용
    public virtual void Apply(SkillContext ctx, SkillData data, int tier) { }
    public virtual void Remove(SkillContext ctx, SkillData data, int tier) { }
}
