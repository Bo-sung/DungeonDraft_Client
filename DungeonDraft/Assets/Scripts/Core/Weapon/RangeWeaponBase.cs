using UnityEngine;

/// <summary>
/// 원거리 무기 기본 클래스
///
/// 설명:
/// - 모든 원거리 무기의 부모 (활, 석궁, 총 등)
/// - 발사체 생성 및 발사 담당
/// - ProjectilePool 사용으로 효율적 관리
/// - 차지, 연속 사격 등 다양한 공격 지원
///
/// 사용 예시:
/// public class BowWeapon : RangeWeaponBase { ... }
/// </summary>
public abstract class RangeWeaponBase : WeaponBase
{
    [Header("발사체")]
    [SerializeField] protected float projectileSpeed = 15f;
    [SerializeField] protected float projectileLifetime = 10f;

    protected LayerMask targetLayer;

    // 공격 상태
    protected bool isPrimaryAttacking;
    protected bool isSecondaryAttacking;
    protected float primaryAttackTimer;

    protected bool CanPrimaryAttack => !isPrimaryAttacking && CanUsePrimary;

    // ── 대시 ────────────────────────────────
    protected bool isDashing;
    protected float dashTimer;
    protected Vector3 dashDirection;
    protected Rigidbody ownerRb;

    // 공격 상태 확인
    public override bool IsPrimaryAttacking => isPrimaryAttacking;
    public override bool IsSecondaryAttacking => isSecondaryAttacking;
    public override bool CanMoveWhileSecondaryAttacking => false;  // 원거리 무기는 차지 중 이동 불가

    protected override void OnInitialize()
    {
        ownerRb = owner.GetComponent<Rigidbody>();
        // 소유자의 팀에 따라 타겟 레이어 자동 설정
        targetLayer = GameConstants.GetTargetLayerForOwner(owner.gameObject.layer);
    }

    protected void StartPrimaryAttack(float duration)
    {
        isPrimaryAttacking = true;
        primaryAttackTimer = duration;
        StartPrimaryCooldown();
    }

    protected virtual void FixedUpdate()
    {
        if (isDashing)
            UpdateDash();

        UpdateWeaponCooldowns(Time.fixedDeltaTime);

        if (isPrimaryAttacking)
        {
            primaryAttackTimer -= Time.fixedDeltaTime;
            if (primaryAttackTimer <= 0f)
            {
                isPrimaryAttacking = false;
                weaponAnimator?.PlayIdle();
            }
        }
    }

    protected void StartDash(Vector3 direction)
    {
        isDashing = true;
        dashTimer = 0f;
        dashDirection = new Vector3(direction.x, 0f, direction.z).normalized;
    }

    protected virtual void UpdateDash()
    {
        dashTimer += Time.fixedDeltaTime;
        float t = Mathf.Clamp01(dashTimer / data.dashDuration);
        float prevT = Mathf.Clamp01((dashTimer - Time.fixedDeltaTime) / data.dashDuration);
        float delta = data.dashCurve.Evaluate(t) - data.dashCurve.Evaluate(prevT);

        // 전방 적 감지 → 대시 중단
        if (data.dashCollisionRadius > 0f)
        {
            Vector3 checkPos = ownerRb.position + dashDirection * data.dashCollisionRadius;
            if (Physics.CheckSphere(checkPos, data.dashCollisionRadius, targetLayer))
            {
                StopDash();
                return;
            }
        }

        ownerRb.MovePosition(ownerRb.position + dashDirection * (delta * data.dashDistance));

        if (t >= 1f)
            StopDash();
    }

    protected void StopDash()
    {
        isDashing = false;
        ownerRb.linearVelocity = new Vector3(0f, ownerRb.linearVelocity.y, 0f);
    }

    // ── 발사체 공격 ────────────────────────────

    /// <summary>
    /// 발사체 발사 (기본)
    /// </summary>
    protected virtual void ExecuteRangeAttack(float damage)
    {
        ExecuteRangeAttack(damage, 1f);
    }

    /// <summary>
    /// 발사체 발사 (속도 배율 적용)
    /// 차지율, 추가 강화 등에 사용
    /// </summary>
    protected virtual void ExecuteRangeAttack(float damage, float speedMultiplier)
    {
        var projectile = PoolManager.Projectile.Get<ArrowProjectile>();

        if (projectile == null)
        {
            DLog.Error("[RangeWeaponBase] Failed to get ArrowProjectile from pool!");
            return;
        }

        // 발사 위치와 방향
        Vector3 direction = owner.transform.forward;
        Vector3 spawnPos = GetProjectileSpawnPosition(direction);

        // 속도 계산
        float speed = projectileSpeed * speedMultiplier;

        // 초기화
        projectile.Init(spawnPos, direction, speed, damage, projectileLifetime);
        projectile.SetOwner(owner);
        projectile.SetImpactPolicy(data.projectileCanPierce, data.projectileCanRicochet, data.projectileRicochetLimit);
        projectile.SetTargetLayer(targetLayer);
    }

    /// <summary>
    /// 다중 발사체 발사 (부채꼴)
    /// </summary>
    protected void ExecuteSpreadAttack(float damage, int projectileCount, float spreadAngle)
    {
        Vector3 baseDir = owner.transform.forward;

        float angleStep = spreadAngle / (projectileCount - 1);

        for (int i = 0; i < projectileCount; i++)
        {
            float angle = -spreadAngle / 2f + i * angleStep;
            Vector3 direction = Quaternion.Euler(0, angle, 0) * baseDir;
            Vector3 spawnPos = GetProjectileSpawnPosition(direction);

            var projectile = PoolManager.Projectile.Get<ArrowProjectile>();
            if (projectile == null) continue;

            projectile.Init(spawnPos, direction, projectileSpeed, damage, projectileLifetime);
            projectile.SetOwner(owner);
            projectile.SetImpactPolicy(data.projectileCanPierce, data.projectileCanRicochet, data.projectileRicochetLimit);
            projectile.SetTargetLayer(targetLayer);
        }
    }

    private Vector3 GetProjectileSpawnPosition(Vector3 direction)
    {
        const float spawnOffset = 0.75f;
        Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);
        if (flatDirection.sqrMagnitude < 0.001f)
            flatDirection = owner.transform.forward;

        return owner.transform.position + flatDirection.normalized * spawnOffset;
    }
}
