using UnityEngine;

/// <summary>
/// 지팡이 무기
///
/// 설명:
/// - 좌클릭: 마법 투사체 발사
/// - 우클릭: 마법 배리어 (방어 상태 유지, 지속 마나 소모)
/// - 대시: 단거리 순간이동
/// </summary>
public class StaffWeapon : RangeWeaponBase
{
    [Header("마법 배리어")]
    [SerializeField] private float barrierManaPerSecond = 5f;

    [Header("대시")]
    [SerializeField] private float dashDistance = 5f;

    private const string BARRIER_MANA_SOURCE = "StaffBarrier";
    private BaseEntity owner_entity;
    private bool isBarrierActive;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        owner_entity = owner;
    }

    // ── Primary (마법 투사체) ─────────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ExecuteRangeAttack(data.primaryDamage);
        DLog.Info("[Staff] 마법 투사체 발사");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (마법 배리어) ────────────────

    public override void SecondaryAttack()
    {
        if (!CanUseSecondary) return;

        isSecondaryAttacking = true;
        isBarrierActive = true;
        owner_entity.AddManaConsumption(barrierManaPerSecond, BARRIER_MANA_SOURCE);
        weaponAnimator?.TriggerAttackSecondary();
        DLog.Info("[Staff] 마법 배리어 시작");
    }

    public override void SecondaryAttackHeld(float holdTime) { }

    public override void SecondaryAttackRelease(float holdTime)
    {
        StopBarrier();
    }

    private void StopBarrier()
    {
        if (!isBarrierActive) return;

        isSecondaryAttacking = false;
        isBarrierActive = false;
        owner_entity.RemoveManaConsumption(BARRIER_MANA_SOURCE);
        weaponAnimator?.PlayIdle();
        DLog.Info("[Staff] 마법 배리어 해제");
    }

    // ── Dash (단거리 순간이동) ─────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;

        // 배리어 중이면 취소
        if (isBarrierActive)
        {
            StopBarrier();
        }

        Vector3 dashDir = new Vector3(direction.x, 0f, direction.y);
        if (dashDir.magnitude < 0.1f) return;

        // 순간이동: 목표 위치로 즉시 이동
        Vector3 teleportDir = dashDir.normalized * dashDistance;
        Vector3 newPos = ownerRb.position + teleportDir;

        ownerRb.MovePosition(newPos);
        weaponAnimator?.TriggerDash();
        DLog.Info("[Staff] 단거리 순간이동");
    }

    // ── 상태 프로퍼티 ─────────────────────────

    public override bool IsBlocking => isBarrierActive;
    public override bool CanMoveWhileSecondaryAttacking => true;

    // ── Update 오버라이드 ──────────────────────

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        // 배리어 중 마나 0이면 강제 해제
        if (isBarrierActive && owner_entity.CurrentMana <= 0f)
        {
            StopBarrier();
            DLog.Info("[Staff] 마나 부족으로 배리어 강제 해제");
        }
    }
}
