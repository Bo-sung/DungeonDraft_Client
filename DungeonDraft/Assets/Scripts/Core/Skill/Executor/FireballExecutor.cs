using UnityEngine;
using DungeonDraft.Skill;

/// <summary>
/// 화염탄 스킬 실행자
///
/// 설명:
/// - 즉발형 범위 스킬
/// - SkillProjectile 발사 (추적 없음)
/// - 충돌 시 범위 내 적들에게 피해
/// - 생명시간 후 범위 내 남은 적들에게 피해
///
/// 사용 예시:
/// SkillData:
///   - damage: 20
///   - speed: 15
///   - radius: 3
///   - lifetime: 5
/// </summary>
public class FireballExecutor : InstantExecutor
{
    protected override void Execute(SkillContext ctx, SkillData data, int tier)
    {
        // 풀에서 SkillProjectile 획득
        var projectile = PoolManager.Projectile.Get<SkillProjectile>();

        if (projectile == null)
        {
            DLog.Error("[FireballExecutor] Failed to get SkillProjectile from pool!");
            return;
        }

        // 파라미터 추출
        float baseDamage = data.GetFloat("damage", 20f);
        float speed = data.GetFloat("speed", 15f);
        float radius = data.GetFloat("radius", 3f);
        float lifetime = data.GetFloat("lifetime", 5f);

        // 티어 배율 적용
        float damage = baseDamage * data.GetMultiplier(tier);

        // 방향 (시전자 바라보는 방향)
        Vector3 direction = ctx.SpawnPoint.forward;

        // 초기화
        projectile.Init(ctx.SpawnPoint.position + direction.normalized * 0.75f, direction, speed, damage, lifetime);
        projectile.SetOwner(ctx.Owner);
        projectile.SetTargetLayer(ctx.TargetLayer);
        projectile.SetSkillRadius(radius);

        // 사운드/이펙트 재생 (선택)
        var sfx = data.GetAudio("castSound");
        if (sfx != null)
            ctx.EffectPlayer.PlaySfx(sfx);
    }
}
