using UnityEngine;

/// <summary>
/// 활 무기
///
/// 설명:
/// - 기본 공격: 단일 화살 발사
/// - 강화 공격: 차지해서 속도 증가
/// - 대시: 좌우 구르기
/// </summary>
public class BowWeapon : RangeWeaponBase
{
    [Header("차지")]
    [SerializeField] private float maxChargeTime = 1.5f;

    private float chargeTime;
    private bool isCharging;

    // ── Primary (단일 발사) ────────────────────

    public override void PrimaryAttack()
    {
        ExecuteRangeAttack(data.primaryDamage);
        Debug.Log("[Bow] 화살 발사");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (차지 공격) ──────────────────

    public override void SecondaryAttack()
    {
        isCharging = true;
        isSecondaryAttacking = true;
        chargeTime = 0f;
        Debug.Log("[Bow] 차지 시작");
    }

    public override void SecondaryAttackHeld(float holdTime)
    {
        chargeTime = holdTime;
    }

    public override void SecondaryAttackRelease(float holdTime)
    {
        isCharging = false;
        isSecondaryAttacking = false;
        // 차지 비율에 따라 속도 증가 (1.0 ~ 2.0배)
        float chargeRatio = Mathf.Clamp01(holdTime / maxChargeTime);
        float speedMultiplier = Mathf.Lerp(1f, 2f, chargeRatio);

        ExecuteRangeAttack(data.secondaryDamage, speedMultiplier);
        Debug.Log($"[Bow] 차지 발사 / 배율: {speedMultiplier:F2}");
    }

    // ── Dash (좌우 구르기) ─────────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;

        // 차지 중이면 취소
        if (isCharging)
        {
            isCharging = false;
            isSecondaryAttacking = false;
            chargeTime = 0f;
            weaponAnimator?.PlayIdle();
            Debug.Log("[Bow] 대시 - 차지 취소");
        }

        // 좌우만 반응
        Vector3 dashDir = new Vector3(direction.x, 0f, 0f);
        if (dashDir.magnitude < 0.1f) return;

        StartDash(dashDir.normalized);
        Debug.Log("[Bow] 구르기");
    }

    public bool IsCharging => isCharging;
}
