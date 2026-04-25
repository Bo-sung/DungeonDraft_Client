using UnityEngine;

public class GreatSwordWeapon : MeleeWeaponBase
{
    private float chargeTime;

    // ── Primary (강타) ─────────────────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ExecuteMeleeAttack(data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
        Debug.Log("[Greatsword] 강타");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (차지 공격) ──────────────────

    public override void SecondaryAttack()
    {
        chargeTime = 0f;
        Debug.Log("[Greatsword] 차지 시작");
    }

    public override void SecondaryAttackHeld(float holdTime)
    {
        chargeTime = holdTime;
    }

    public override void SecondaryAttackRelease(float holdTime)
    {
        if (!CanSecondaryAttack) return;

        StartSecondaryAttack(data.secondaryDuration);
        weaponAnimator?.TriggerAttackSecondary();

        float damageMultiplier = Mathf.Clamp(holdTime, 1f, 3f);
        ExecuteMeleeAttack(
            data.secondaryDamage * damageMultiplier,
            data.secondaryRadius,
            data.secondaryAngle,
            data.secondaryDuration);
        Debug.Log($"[Greatsword] 차지 공격 / 배율: {damageMultiplier}");
    }

    // ── Dash (막고 뒤로 스텝) ──────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;
        StartDash(-direction); // 뒤로 이동
        Debug.Log("[Greatsword] 뒤로 스텝");
    }
}
