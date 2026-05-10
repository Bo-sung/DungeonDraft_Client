using UnityEngine;

/// <summary>
/// 활 무기
///
/// 설명:
/// - 기본 공격: 단일 화살 발사
/// - 강화 공격: 우클릭 차지해서 풀 차지 시 자동 발사
/// - 우클릭 중: 대시 제외 모든 입력 차단
/// - 대시: 좌우 구르기 (우클릭 중도 가능, 차지 취소)
/// </summary>
public class BowWeapon : RangeWeaponBase
{
    [Header("차지")]
    [SerializeField] private float maxChargeTime = 1.5f;

    private float chargeTime;
    private bool isCharging;
    public System.Action onChargeStart;
    public System.Action onChargeFinish;
    public System.Action onChargeCancel;

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        if (isCharging)
        {
            if (chargeTime < maxChargeTime)
            {
                UpdateCharge();
            }
            else
            {
                FinishCharge();
            }
        }
    }

    private void StartCharge()
    {
        isCharging = true;
        isSecondaryAttacking = true;
        chargeTime = 0f;
        StartSecondaryCooldown();
        DLog.Info("[Bow] 우클릭 차지 시작");
        onChargeStart?.Invoke();
    }

    private void UpdateCharge()
    {
        chargeTime += Time.fixedDeltaTime;
    }

    private void FinishCharge()
    {
        // 풀 차지 후 자동 발사
        isCharging = false;
        isSecondaryAttacking = false;
        float speedMultiplier = 2f; // 풀 차지 = 2.0배
        ExecuteRangeAttack(data.secondaryDamage, speedMultiplier);
        DLog.Info($"[Bow] 풀 차지 자동 발사 / 배율: {speedMultiplier:F2}");
        chargeTime = 0;
        onChargeFinish?.Invoke();
    }

    private void CancelCharge()
    {
        isCharging = false;
        isSecondaryAttacking = false;
        chargeTime = 0f;
        weaponAnimator?.PlayIdle();
        DLog.Info("[Bow] 대시 - 차지 취소");
        onChargeCancel?.Invoke();
    }

    // ── Primary (단일 발사) ────────────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ExecuteRangeAttack(data.primaryDamage);
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Secondary (차지 공격) ──────────────────

    public override void SecondaryAttack()
    {
        if (!CanUseSecondary)
        {
            return;
        }

        StartCharge();
    }

    public override void SecondaryAttackHeld(float holdTime)
    {

    }

    public override void SecondaryAttackRelease(float holdTime)
    {

    }

    // ── Dash (좌우 구르기) ─────────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing)
            return;

        // 차지 중이면 취소
        if (isCharging)
        {
            CancelCharge();
        }

        // 좌우만 반응
        Vector3 dashDir = new Vector3(direction.x, 0f, 0f);
        if (dashDir.magnitude < 0.1f) return;

        StartDash(dashDir.normalized);
    }
}
