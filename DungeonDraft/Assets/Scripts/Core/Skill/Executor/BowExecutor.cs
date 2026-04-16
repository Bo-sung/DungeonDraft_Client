using UnityEngine;
using DungeonDraft.Skill;

/// <summary>
/// 활 스킬 실행자
///
/// 설명:
/// - 차지형 기본공격
/// - ArrowProjectile 발사
/// - 차지 시간에 따라 속도 증가 (거리 증가)
/// - 첫 충돌 시 피해
/// - 생명시간 후 소멸
///
/// 사용 예시:
/// SkillData:
///   - baseDamage: 10
///   - baseSpeed: 15
///   - maxChargeTime: 1.5
///   - lifetime: 10
/// </summary>
public class BowExecutor : ChargeExecutor
{
    protected override void Execute(SkillContext ctx, SkillData data, int tier, float chargeRatio)
    {
        // 풀에서 ArrowProjectile 획득
        var arrow = PoolManager.Projectile.Get<ArrowProjectile>();

        if (arrow == null)
        {
            Debug.LogError("[BowExecutor] Failed to get ArrowProjectile from pool!");
            return;
        }

        // 파라미터 추출
        float baseDamage = data.GetFloat("damage", 10f);
        float baseSpeed = data.GetFloat("speed", 15f);
        float lifetime = data.GetFloat("lifetime", 10f);

        // 티어 배율 적용
        float damage = baseDamage * data.GetMultiplier(tier);

        // 차지 비율에 따라 속도 증가 (1.0 ~ 2.0배)
        float speedMultiplier = Mathf.Lerp(1f, 2f, chargeRatio);
        float speed = baseSpeed * speedMultiplier;

        // 방향
        Vector3 direction = ctx.SpawnPoint.forward;

        // 초기화
        arrow.Init(ctx.SpawnPoint.position, direction, speed, damage, lifetime);
        arrow.SetTargetLayer(ctx.TargetLayer);

        // 사운드/이펙트 재생 (선택)
        var sfx = data.GetAudio("releaseSound");
        if (sfx != null)
            ctx.EffectPlayer.PlaySfx(sfx);
    }

    protected override void OnChargeStart(SkillContext ctx, SkillData data, int tier)
    {
        // 차지 시작 이펙트/사운드 (선택)
        var sfx = data.GetAudio("chargeStartSound");
        if (sfx != null)
            ctx.EffectPlayer.PlaySfx(sfx);
    }

    protected override void OnCharging(SkillContext ctx, SkillData data, int tier, float holdTime)
    {
        // 차지 중 시각 피드백 (필요시)
        float maxChargeTime = data.GetFloat("maxChargeTime", 1.5f);
        float chargeRatio = Mathf.Clamp01(holdTime / maxChargeTime);
        // Debug.Log($"[BowExecutor] Charging: {chargeRatio:P0}");
    }
}
