using UnityEngine;

public abstract class ChargeExecutor : SkillExecutor
{
    private bool isCharging;

    public override void OnPressed(SkillContext ctx, SkillData data, int tier)
    {
        isCharging = true;
        OnChargeStart(ctx, data, tier);
    }

    public override void OnHeld(SkillContext ctx, SkillData data, int tier, float holdTime)
    {
        if (!isCharging) return;
        OnCharging(ctx, data, tier, holdTime);
    }

    public override void OnReleased(SkillContext ctx, SkillData data, int tier, float holdTime)
    {
        if (!isCharging) return;
        isCharging = false;
        float maxChargeTime = data.GetFloat("maxChargeTime", 2f);
        float chargeRatio = Mathf.Clamp01(holdTime / maxChargeTime);
        Execute(ctx, data, tier, chargeRatio);
    }

    protected virtual void OnChargeStart(SkillContext ctx, SkillData data, int tier) { }
    protected virtual void OnCharging(SkillContext ctx, SkillData data, int tier, float holdTime) { }
    protected abstract void Execute(SkillContext ctx, SkillData data, int tier, float chargeRatio);
}
