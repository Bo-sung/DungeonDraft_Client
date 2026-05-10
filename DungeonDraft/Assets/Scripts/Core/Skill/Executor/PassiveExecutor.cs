/// <summary>
/// 패시브 스킬 실행자
///
/// 설명:
/// - 패시브 스킬 획득/티어업 시 StatSystem에 수정자를 추가한다.
/// - Remove()는 RemoveModifiersBySource(data)로 기존 수정자를 모두 제거한다.
/// - 파라미터 키 기반으로 StatType을 결정한다.
///
/// SkillData floatParam 키 → StatType 매핑:
///   hpRegenPerSec → HpRegen  (Flat)
///   attackBonus   → Attack   (Flat)
///   speedBonus    → MoveSpeed (Flat)
///   defenseBonus  → Defense  (Flat)
///   maxHpBonus    → MaxHp    (Flat)
///   manaRegenBonus→ ManaRegen (Flat)
/// </summary>
public class PassiveExecutor : SkillExecutor
{
    public override void OnPressed(SkillContext ctx, SkillData data, int tier) { }

    public override void Apply(SkillContext ctx, SkillData data, int tier)
    {
        float multiplier = data.GetMultiplier(tier);
        bool applied = false;

        applied |= TryApply(ctx, data, "hpRegenPerSec",   StatType.HpRegen,   multiplier);
        applied |= TryApply(ctx, data, "attackBonus",     StatType.Attack,    multiplier);
        applied |= TryApply(ctx, data, "speedBonus",      StatType.MoveSpeed, multiplier);
        applied |= TryApply(ctx, data, "defenseBonus",    StatType.Defense,   multiplier);
        applied |= TryApply(ctx, data, "maxHpBonus",      StatType.MaxHp,     multiplier);
        applied |= TryApply(ctx, data, "manaRegenBonus",  StatType.ManaRegen, multiplier);

        if (!applied)
            DLog.Warning($"[PassiveExecutor] {data.skillName}: 인식된 floatParam 없음 — 효과 미적용");
    }

    public override void Remove(SkillContext ctx, SkillData data, int tier)
    {
        ctx.StatSystem.RemoveModifiersBySource(data);
        DLog.Info($"[PassiveExecutor] {data.skillName} 제거");
    }

    private bool TryApply(SkillContext ctx, SkillData data, string key, StatType statType, float multiplier)
    {
        var param = data.floatParams.Find(p => p.key == key);
        if (param == null) return false;

        float value = param.value * multiplier;
        ctx.StatSystem.AddModifier(new StatModifier(statType, value, ModifierType.Flat, data));
        DLog.Info($"[PassiveExecutor] {data.skillName} 적용 / {statType} +{value:F2} (tier multiplier {multiplier:F2})");
        return true;
    }
}
