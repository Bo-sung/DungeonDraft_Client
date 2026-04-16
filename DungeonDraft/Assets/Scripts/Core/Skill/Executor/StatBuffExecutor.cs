using UnityEngine;

public class StatBuffExecutor : SkillExecutor
{
    public override void OnPressed(SkillContext ctx, SkillData data, int tier) { }

    public override void Apply(SkillContext ctx, SkillData data, int tier)
    {
        var statType = System.Enum.Parse<StatType>(data.GetFloat("statType", 0).ToString());
        float value = data.GetFloat("value") * data.GetMultiplier(tier);
        var modType = data.GetFloat("isPercent", 0) > 0f
                        ? ModifierType.Percent : ModifierType.Flat;

        ctx.StatSystem.AddModifier(
            new StatModifier(statType, value, modType, data));

        Debug.Log($"[StatBuffExecutor] {data.skillName} 적용 / {statType} +{value}");
    }

    public override void Remove(SkillContext ctx, SkillData data, int tier)
    {
        ctx.StatSystem.RemoveModifiersBySource(data);
        Debug.Log($"[StatBuffExecutor] {data.skillName} 제거");
    }
}
