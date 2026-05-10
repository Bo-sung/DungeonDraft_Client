using UnityEngine;

public class SwordShieldWeapon : MeleeWeaponBase
{
    // 방패 막기 상태
    private bool isBlocking;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        // 방패 막기는 이동/방향 가능
        canMoveWhileSecondaryAttacking = true;
        canRotateWhileSecondaryAttacking = true;
    }

    private int remainingBlocks;

    public override bool IsBlocking => isBlocking;

    public override bool TryBlock(Vector3 attackDirection, out float damageMultiplier)
    {
        damageMultiplier = 1f;
        if (!isBlocking) return false;

        float angle = Vector3.Angle(-attackDirection, transform.forward);
        if (angle > data.blockAngle * 0.5f) return false;

        switch (data.blockMode)
        {
            case BlockMode.DamageReduction:
                damageMultiplier = 1f - data.blockReductionRate;
                return true;

            case BlockMode.Counter:
                if (remainingBlocks <= 0) return false;
                remainingBlocks--;
                damageMultiplier = 0f;
                if (remainingBlocks <= 0) ForceStopBlocking();
                return true;
        }
        return false;
    }

    private void ForceStopBlocking()
    {
        isBlocking = false;
        isSecondaryAttacking = false;
        secondaryAttackTimer = 0f;
        weaponAnimator?.PlayIdle();
    }

    // ── Primary (기본 베기) ────────────────────

    public override void PrimaryAttack()
    {
        if (isBlocking || !CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ScheduleMeleeAttack(data.primaryHitDelay, data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
    }

    public override void PrimaryAttackHeld(float holdTime)
    {
        // 현재 공격이 끝났으면 자동으로 다시 공격
        if (!isPrimaryAttacking && CanPrimaryAttack)
        {
            StartPrimaryAttack(data.primaryDuration);
            weaponAnimator?.TriggerAttackPrimary();
            ScheduleMeleeAttack(data.primaryHitDelay, data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
        }
    }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (방패 막기) ──────────────────

    public override void SecondaryAttack()
    {
        if (!CanSecondaryAttack) return;

        StartSecondaryAttack(data.secondaryDuration);
        isBlocking = true;
        if (data.blockMode == BlockMode.Counter)
            remainingBlocks = data.blockMaxCount;
        weaponAnimator?.TriggerAttackSecondary();
    }

    public override void SecondaryAttackHeld(float holdTime)
    {
        // 현재 공격이 끝났으면 자동으로 다시 공격
        if (!isSecondaryAttacking && CanSecondaryAttack)
        {
            StartSecondaryAttack(data.secondaryDuration);
            weaponAnimator?.TriggerAttackSecondary();
        }
    }

    public override void SecondaryAttackRelease(float holdTime)
    {
        isBlocking = false;
    }

    // ── Dash (앞으로 구르기) ───────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;

        // 공격 중이면 취소
        if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            isBlocking = false;
            primaryAttackTimer = 0f;
            secondaryAttackTimer = 0f;
            CancelPendingAttack();
            weaponAnimator?.PlayIdle();
            DLog.Info("[SwordShield] 대시 - 공격 취소");
        }

        Vector3 dashDir = new Vector3(direction.x, 0f, direction.y);
        if (dashDir.magnitude < 0.1f) return;

        StartDash(dashDir.normalized);
        DLog.Info("[SwordShield] 구르기");
    }
}
