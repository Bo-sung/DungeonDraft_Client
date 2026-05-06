using UnityEngine;

public class GreatSwordWeapon : MeleeWeaponBase
{
    [Header("차지 공격")]
    [SerializeField] private float maxChargeTime = 3f; // 최대 차지 시간 (초)

    protected override void OnInitialize()
    {
        base.OnInitialize();
        // 차지 공격 중 자리 고정
        canMoveWhileSecondaryAttacking = false;
        canRotateWhileSecondaryAttacking = false;
    }

    // ── Primary (강타) ──────────────────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ExecuteMeleeAttack(data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
        DLog.Info("[Greatsword] 강타");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (차지 공격) ──────────────────

    public override void SecondaryAttack()
    {
        if (isSecondaryAttacking) return; // 이미 차지/스윙 중

        // 차지 단계 시작: 큰 타이머로 유지 (Release 전까지 유지)
        isSecondaryAttacking = true;
        secondaryAttackTimer = maxChargeTime + 1f;
        DLog.Info("[Greatsword] 차지 시작");
    }

    public override void SecondaryAttackHeld(float holdTime) { }

    public override void SecondaryAttackRelease(float holdTime)
    {
        if (!isSecondaryAttacking) return;

        // 차지 단계 종료 → 스윙 단계로 전환
        isSecondaryAttacking = false;
        secondaryAttackTimer = 0f;

        // 차지 비율에 따른 데미지 배율 (1.0x ~ 3.0x)
        float chargeRatio = Mathf.Clamp01(holdTime / maxChargeTime);
        float damageMultiplier = Mathf.Lerp(1f, 3f, chargeRatio);

        // 스윙 단계 실행 (타이머 기반 이동 제한 + 판정)
        StartSecondaryAttack(data.secondaryDuration);
        weaponAnimator?.TriggerAttackSecondary();
        ExecuteMeleeAttack(
            data.secondaryDamage * damageMultiplier,
            data.secondaryRadius,
            data.secondaryAngle,
            data.secondaryDuration);
        DLog.Info($"[Greatsword] 차지 공격 / 배율: {damageMultiplier:F2}x (차지: {chargeRatio:P0})");
    }

    // ── Dash (막고 뒤로 스텝) ──────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;

        // 공격 중이면 취소
        if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            primaryAttackTimer = 0f;
            secondaryAttackTimer = 0f;
            weaponAnimator?.PlayIdle();
            DLog.Info("[Greatsword] 대시 - 공격 취소");
        }

        StartDash(-direction); // 뒤로 이동
        DLog.Info("[Greatsword] 뒤로 스텝");
    }
}
