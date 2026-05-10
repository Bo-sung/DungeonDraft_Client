using UnityEngine;

/// <summary>
/// 아이스 빔 스킬 실행자
///
/// 설명:
/// - Sustain 타입: 입력을 유지하는 동안 전방 직선 범위에 지속 피해
/// - tickInterval마다 OverlapBox로 빔 범위 내 대상 피해
/// - AttackRangeRenderer Line 타입으로 피격 범위 시각화
/// - 입력 종료 시 시각화 즉시 제거
///
/// SkillData 파라미터:
///   damagePerSecond : 초당 피해 (없으면 "damage" 폴백, 기본 5)
///   tickInterval    : 판정 주기(초) (기본 0.3)
///   range           : 빔 길이 (없으면 "radius" 폴백, 기본 5)
///   width           : 빔 너비 (기본 2)
///   manaPerSecond   : 초당 마나 소모 (SkillComponent가 처리)
/// </summary>
public class IceBeamExecutor : SustainExecutor
{
    private int rangeVisualizationId = -1;
    private float beamRange;

    // ===== Lifecycle =====

    protected override void OnStart(SkillContext ctx, SkillData data, int tier)
    {
        beamRange = data.GetFloat("range", data.GetFloat("radius", 5f));
        RegisterVisualization(ctx, data);
        DLog.Info("[IceBeam] 빔 시작");
    }

    protected override void OnSustain(SkillContext ctx, SkillData data, int tier, float holdTime)
    {
        float tickInterval = data.GetFloat("tickInterval", 0.3f);

        // holdTime 기반 tick: FloorToInt 비교로 fixedUpdate 단위 정밀 제어
        float prevTime = holdTime - Time.fixedDeltaTime;
        if (Mathf.FloorToInt(holdTime / tickInterval) > Mathf.FloorToInt(prevTime / tickInterval))
            FireTick(ctx, data, tier, tickInterval);

        UpdateVisualization(ctx);
    }

    protected override void OnEnd(SkillContext ctx, SkillData data, int tier)
    {
        UnregisterVisualization();
        DLog.Info("[IceBeam] 빔 종료");
    }

    // ===== 피해 판정 =====

    private void FireTick(SkillContext ctx, SkillData data, int tier, float tickInterval)
    {
        float damagePerSecond = data.GetFloat("damagePerSecond", data.GetFloat("damage", 5f));
        float tickDamage = damagePerSecond * tickInterval * data.GetMultiplier(tier);
        float width = data.GetFloat("width", 2f);

        Vector3 origin = ctx.SpawnPoint.position;
        Vector3 forward = ctx.SpawnPoint.forward;

        // 빔 중심: 시전자 앞 beamRange/2 지점, 회전 적용
        Vector3 center = origin + forward * (beamRange * 0.5f);
        Vector3 halfExtents = new Vector3(width * 0.5f, 1f, beamRange * 0.5f);
        Quaternion rotation = Quaternion.LookRotation(forward);

        Collider[] hits = Physics.OverlapBox(center, halfExtents, rotation, ctx.TargetLayer);
        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent<IDamageable>(out var damageable))
                continue;

            // owner 제외
            if (damageable is BaseEntity entity && ReferenceEquals(entity, ctx.Owner))
                continue;

            damageable.TakeDamage(tickDamage, origin);
            DLog.Combat($"[IceBeam] {hit.gameObject.name} 피해 {tickDamage:F1}");
        }
    }

    // ===== 범위 시각화 =====

    private void RegisterVisualization(SkillContext ctx, SkillData data)
    {
        if (AttackRangeRenderer.Instance == null) return;

        float width = data.GetFloat("width", 2f);

        var effectData = new AttackEffectData
        {
            type    = AttackEffectType.Line,
            origin  = ctx.SpawnPoint.position,
            forward = ctx.SpawnPoint.forward,
            radius  = beamRange,   // Line 타입: radius = 길이
            angle   = width,       // Line 타입: angle  = 너비
            duration = 600f        // 유지 중 만료 방지용 충분한 duration
        };

        rangeVisualizationId = AttackRangeRenderer.Instance.Register(effectData);
    }

    private void UpdateVisualization(SkillContext ctx)
    {
        if (AttackRangeRenderer.Instance == null || rangeVisualizationId < 0) return;

        AttackRangeRenderer.Instance.UpdateEffect(
            rangeVisualizationId,
            ctx.SpawnPoint.position,
            ctx.SpawnPoint.forward,
            beamRange
        );
    }

    private void UnregisterVisualization()
    {
        if (rangeVisualizationId < 0) return;
        AttackRangeRenderer.Instance?.Unregister(rangeVisualizationId);
        rangeVisualizationId = -1;
    }
}
