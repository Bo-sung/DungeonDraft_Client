using UnityEngine;

public class SpearWeapon : MeleeWeaponBase
{
    [Header("연속 찌르기")]
    [SerializeField] private int thrustCount = 4;
    [SerializeField] private float thrustInterval = 0.15f;

    private float thrustTimer;
    private int thrustRemaining;
    private bool isThrsting;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        // 연속 찌르기는 자리 고정
        canMoveWhileSecondaryAttacking = false;
        canRotateWhileSecondaryAttacking = false;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        UpdateThrust();
    }

    // ── Primary (찌르기) ───────────────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ScheduleMeleeAttack(data.primaryHitDelay, data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
        DLog.Info("[Spear] 찌르기");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (연속 찌르기) ────────────────

    public override void SecondaryAttack()
    {
        if (isThrsting || !CanSecondaryAttack) return;

        isThrsting = true;
        thrustRemaining = thrustCount;
        thrustTimer = 0f;

        float totalDuration = thrustCount * thrustInterval;
        StartSecondaryAttack(totalDuration);
        weaponAnimator?.TriggerAttackSecondary();
        DLog.Info("[Spear] 연속 찌르기 시작");
    }

    public override void SecondaryAttackHeld(float holdTime) { }
    public override void SecondaryAttackRelease(float holdTime) { }

    private void UpdateThrust()
    {
        if (!isThrsting) return;

        thrustTimer += Time.fixedDeltaTime;
        if (thrustTimer >= thrustInterval)
        {
            thrustTimer = 0f;
            ExecuteMeleeAttack(
                data.secondaryDamage,
                data.secondaryRadius,
                data.secondaryAngle,
                thrustInterval);
            thrustRemaining--;
            DLog.Info($"[Spear] 찌르기 {thrustCount - thrustRemaining}/{thrustCount}");

            if (thrustRemaining <= 0)
                isThrsting = false;
        }
    }

    // ── Dash (앞으로 돌진) ─────────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;

        // 공격 중이면 취소
        if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            isThrsting = false;
            primaryAttackTimer = 0f;
            secondaryAttackTimer = 0f;
            thrustTimer = 0f;
            thrustRemaining = 0;
            CancelPendingAttack();
            weaponAnimator?.PlayIdle();
            DLog.Info("[Spear] 대시 - 공격 취소");
        }

        Vector3 dashDir = new Vector3(0f, 0f, direction.y);
        if (dashDir.magnitude < 0.1f) return;

        StartDash(dashDir.normalized);
        DLog.Info("[Spear] 돌진");
    }
}
