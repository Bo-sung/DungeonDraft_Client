using UnityEngine;

/// <summary>
/// 권총+방패 무기
///
/// 설명:
/// - 이중 모드 토글형 무기 (원거리 / 근접)
/// - Primary: 권총 사격 (양쪽 모드)
/// - Secondary: 모드 전환 (토글형, 즉발)
/// - Dash: 짧은 돌격 (적중 시 넉백+기절)
///
/// 기획서 사양:
/// - 원거리 모드: 이속↑ (1.2배), 방어 불가
/// - 근접 모드: 이속↓ (0.8배), 방패 막기 활성
/// - 사거리 차이: 모드별 projectileLifetime 다름
/// </summary>
public class PistolShieldWeapon : RangeWeaponBase
{
    [Header("모드 설정")]
    [SerializeField] private float rangedProjectileLifetime = 10f;  // 원거리 모드 사거리
    [SerializeField] private float meleeProjectileLifetime = 3f;    // 근접 모드 사거리 (짧음)
    [SerializeField] private float rangedSpeedMultiplier = 1.2f;    // 원거리 이속
    [SerializeField] private float meleeSpeedMultiplier = 0.8f;     // 근접 이속

    [Header("대시 충돌 효과")]
    [SerializeField] private float dashKnockbackForce = 30f;  // 대시 충돌 시 넉백 강도
    [SerializeField] private float dashStunDuration = 0.5f;   // 대시 충돌 시 기절 지속 시간

    private enum Mode { Ranged, Melee }
    private Mode currentMode = Mode.Ranged;

    // 방패 막기 상태
    private bool isBlocking;

    // ── Properties ────────────────────────────

    public override bool IsBlocking => isBlocking;
    public override float MoveSpeedMultiplier => (currentMode == Mode.Ranged) ? rangedSpeedMultiplier : meleeSpeedMultiplier;

    // ── Initialization ────────────────────────

    protected override void OnInitialize()
    {
        base.OnInitialize();
        currentMode = Mode.Ranged;
        isBlocking = false;
    }

    // ── Primary Attack (권총 사격) ─────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ExecuteRangeAttack(data.primaryDamage);
        DLog.Info($"[PistolShield] 사격 (모드: {currentMode})");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary Attack (모드 전환) ──────────

    public override void SecondaryAttack()
    {
        if (!CanUseSecondary) return;

        // 토글형 모드 전환 (즉발)
        currentMode = (currentMode == Mode.Ranged) ? Mode.Melee : Mode.Ranged;
        isBlocking = (currentMode == Mode.Melee);  // 근접 모드 진입 시 자동 방어 활성

        StartSecondaryCooldown();

        // 애니메이터에 모드 전환 신호
        if (weaponAnimator is PistolShieldWeaponAnimator pistolAnimator)
            pistolAnimator.PlayModeSwitch(currentMode == Mode.Melee);

        DLog.Info($"[PistolShield] 모드 전환 → {currentMode} (방어: {isBlocking})");
    }

    public override void SecondaryAttackHeld(float holdTime) { }
    public override void SecondaryAttackRelease(float holdTime) { }

    // ── Blocking (방패 막기) ───────────────────

    public override bool TryBlock(Vector3 attackDirection, out float damageMultiplier)
    {
        damageMultiplier = 1f;
        if (!isBlocking) return false;

        // 근접 모드가 아니면 실패
        if (currentMode != Mode.Melee) return false;

        // 막기 성공: 데이터의 blockReductionRate 적용
        damageMultiplier = 1f - data.blockReductionRate;
        return true;
    }

    // ── Dash (짧은 돌격) ────────────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;

        Vector3 dashDir = new Vector3(direction.x, 0f, direction.y);
        if (dashDir.magnitude < 0.1f) return;

        // 공격 중이면 취소
        if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            isBlocking = false;
            primaryAttackTimer = 0f;
            weaponAnimator?.PlayIdle();
        }

        StartDash(dashDir.normalized);
        weaponAnimator?.TriggerDash();
        DLog.Info("[PistolShield] 짧은 돌격");
    }

    /// <summary>
    /// 대시 중 물리 판정 - 전방 적 감지 시 넉백+기절 부여
    /// </summary>
    protected override void UpdateDash()
    {
        dashTimer += Time.fixedDeltaTime;
        float t = Mathf.Clamp01(dashTimer / data.dashDuration);
        float prevT = Mathf.Clamp01((dashTimer - Time.fixedDeltaTime) / data.dashDuration);
        float delta = data.dashCurve.Evaluate(t) - data.dashCurve.Evaluate(prevT);

        // 전방 적 감지 → 넉백+기절 부여
        if (data.dashCollisionRadius > 0f)
        {
            Vector3 checkPos = ownerRb.position + dashDirection * data.dashCollisionRadius;
            Collider[] hits = Physics.OverlapSphere(checkPos, data.dashCollisionRadius, targetLayer);

            if (hits.Length > 0)
            {
                foreach (var hit in hits)
                {
                    if (hit.TryGetComponent<BaseEntity>(out var entity))
                    {
                        entity.TakeDamage(new DamageContext
                        {
                            damage = 0f,
                            attackOrigin = ownerRb.position,
                            knockbackForce = dashKnockbackForce,
                            stunDuration = dashStunDuration
                        });
                        DLog.Combat($"[PistolShield] 대시 충돌 - {hit.gameObject.name}에게 넉백({dashKnockbackForce})+기절({dashStunDuration}s) 적용");
                    }
                }
                StopDash();
                return;
            }
        }

        ownerRb.MovePosition(ownerRb.position + dashDirection * (delta * data.dashDistance));

        if (t >= 1f)
            StopDash();
    }

    // ── Projectile Lifetime Override ───────────

    protected override void ExecuteRangeAttack(float damage)
    {
        ExecuteRangeAttack(damage, 1f);
    }

    protected override void ExecuteRangeAttack(float damage, float speedMultiplier)
    {
        var projectile = PoolManager.Projectile.Get<ArrowProjectile>();

        if (projectile == null)
        {
            DLog.Error("[PistolShield] Failed to get ArrowProjectile from pool!");
            return;
        }

        Vector3 direction = owner.transform.forward;
        Vector3 spawnPos = owner.transform.position + direction.normalized * 0.75f;
        float speed = projectileSpeed * speedMultiplier;

        // 모드별 projectileLifetime 설정
        float lifetime = (currentMode == Mode.Ranged) ? rangedProjectileLifetime : meleeProjectileLifetime;

        projectile.Init(spawnPos, direction, speed, damage, lifetime);
        projectile.SetOwner(owner);
        projectile.SetImpactPolicy(data.projectileCanPierce, data.projectileCanRicochet, data.projectileRicochetLimit);
        projectile.SetTargetLayer(targetLayer);

        DLog.Combat($"[PistolShield] 발사체 발사 (lifetime: {lifetime}, 모드: {currentMode})");
    }
}
