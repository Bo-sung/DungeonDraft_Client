using UnityEngine;

public class SwordShieldWeapon : MeleeWeaponBase
{
    // 방패 막기 상태
    private bool isBlocking;

    // ── Primary (기본 베기) ────────────────────

    public override void PrimaryAttack()
    {
        if (isBlocking) return;
        ExecuteMeleeAttack(data.primaryDamage, data.primaryRadius, data.primaryAngle);
        Debug.Log("[SwordShield] 베기");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (방패 막기) ──────────────────

    public override void SecondaryAttack()
    {
        isBlocking = true;
        Debug.Log("[SwordShield] 방패 막기 시작");
    }

    public override void SecondaryAttackHeld(float holdTime) { }

    public override void SecondaryAttackRelease(float holdTime)
    {
        isBlocking = false;
        Debug.Log("[SwordShield] 방패 막기 해제");
    }

    // ── Dash (앞으로 구르기) ───────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;
        StartDash(direction);
        Debug.Log("[SwordShield] 앞으로 구르기");
    }

    public bool IsBlocking => isBlocking;
}
