using UnityEngine;

public class KatanaWeapon : MeleeWeaponBase
{
    [Header("패링 (Secondary)")]
    [SerializeField] private float parryWindowDuration = 0.2f;
    [SerializeField] private float parryInvulnerabilityDuration = 0.3f;

    private float parryWindowTimer;
    private bool isInParryInvulnerability;
    private float parryInvulnerabilityTimer;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        // 패링 중 이동/회전 가능
        canMoveWhileSecondaryAttacking = true;
        canRotateWhileSecondaryAttacking = true;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        // 패링 윈도우 타이머 감소
        if (isSecondaryAttacking && parryWindowTimer > 0f)
        {
            parryWindowTimer -= Time.fixedDeltaTime;
        }

        // 무적 상태 타이머 감소
        if (isInParryInvulnerability)
        {
            parryInvulnerabilityTimer -= Time.fixedDeltaTime;
            if (parryInvulnerabilityTimer <= 0f)
            {
                isInParryInvulnerability = false;
            }
        }
    }

    public override bool IsBlocking => isSecondaryAttacking && parryWindowTimer > 0f;

    public override bool TryBlock(Vector3 attackDirection, out float damageMultiplier)
    {
        damageMultiplier = 1f;

        // 패링 윈도우 내에서만 반응
        if (!isSecondaryAttacking || parryWindowTimer <= 0f)
            return false;

        // 방향 확인 (전방에서의 공격만 패링 가능)
        float angle = Vector3.Angle(-attackDirection, transform.forward);
        if (angle > data.blockAngle * 0.5f)
            return false;

        // 패링 성공: 데미지 0 + 무적 부여
        damageMultiplier = 0f;
        isInParryInvulnerability = true;
        parryInvulnerabilityTimer = parryInvulnerabilityDuration;

        DLog.Combat($"[{System.DateTime.Now:HH:mm:ss.fff}] [Katana] Parry Success! Invulnerability: {parryInvulnerabilityDuration}s");
        return true;
    }

    // ── Primary (고속 베기) ────────────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ScheduleMeleeAttack(data.primaryHitDelay, data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
        DLog.Combat("[Katana] 고속 베기");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (패링) ──────────────────────

    public override void SecondaryAttack()
    {
        if (!CanSecondaryAttack) return;

        StartSecondaryAttack(data.secondaryDuration);
        parryWindowTimer = parryWindowDuration;
        weaponAnimator?.TriggerAttackSecondary();
        DLog.Combat($"[Katana] 패링 시작 (윈도우: {parryWindowDuration}s)");
    }

    public override void SecondaryAttackHeld(float holdTime) { }
    public override void SecondaryAttackRelease(float holdTime) { }

    // ── Dash (45도 대각선 회피) ────────────────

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
            parryWindowTimer = 0f;
            CancelPendingAttack();
            weaponAnimator?.PlayIdle();
            DLog.Info("[Katana] 대시 - 공격 취소");
        }

        // 입력 방향을 기준으로 45도 대각선으로 회피
        Vector3 dashDir = new Vector3(direction.x, 0f, direction.y).normalized;
        if (dashDir.sqrMagnitude > 0.01f)
        {
            // 45도 회전 적용
            dashDir = Quaternion.Euler(0f, 45f, 0f) * dashDir;
        }
        else
        {
            // 입력 없으면 전방 대각선
            dashDir = Quaternion.Euler(0f, 45f, 0f) * transform.forward;
        }

        // 대시 방향 설정
        dashDirection = dashDir.normalized;
        StartDash(new Vector2(dashDirection.x, dashDirection.z));
        DLog.Combat("[Katana] 45도 대각선 회피");
    }
}
