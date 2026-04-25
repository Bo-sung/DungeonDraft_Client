using UnityEngine;

public class SwordShieldWeapon : MeleeWeaponBase
{
    // 방패 막기 상태
    private bool isBlocking;

    // ── Primary (기본 베기) ────────────────────

    public override void PrimaryAttack()
    {
        if (isBlocking || !CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ExecuteMeleeAttack(data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
    }

    public override void PrimaryAttackHeld(float holdTime)
    {
        // 현재 공격이 끝났으면 자동으로 다시 공격
        if (!isPrimaryAttacking && CanPrimaryAttack)
        {
            StartPrimaryAttack(data.primaryDuration);
            weaponAnimator?.TriggerAttackPrimary();
            ExecuteMeleeAttack(data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
        }
    }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (방패 막기) ──────────────────

    public override void SecondaryAttack()
    {
        if (!CanSecondaryAttack) return;

        StartSecondaryAttack(data.secondaryDuration);
        isBlocking = true;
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
        weaponAnimator?.TriggerDash();
        StartDash(direction);
        Debug.Log("[SwordShield] 앞으로 구르기");
    }

    public bool IsBlocking => isBlocking;
}
