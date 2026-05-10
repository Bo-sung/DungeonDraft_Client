using UnityEngine;

public class GreatSwordWeapon : MeleeWeaponBase
{
    [Header("차지 공격")]
    [SerializeField] private float maxChargeTime = 3f;

    private float chargeTime;
    private bool isCharging;

    public System.Action onChargeStart;
    public System.Action onChargeFinish;
    public System.Action onChargeCancel;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        canMoveWhileSecondaryAttacking = false;
        canRotateWhileSecondaryAttacking = false;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        if (isCharging)
        {
            if (chargeTime < maxChargeTime)
                UpdateCharge();
            else
                FinishCharge();
        }
    }

    // ── Primary (3단 콤보) ──────────────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ExecuteMeleeAttack(data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ── Charge State ───────────────────────────

    private void StartCharge()
    {
        isCharging = true;
        isSecondaryAttacking = true;
        // secondaryAttackTimer를 충분히 크게 유지해 base.FixedUpdate()가 차지 중 isSecondaryAttacking을 해제하지 않게 한다
        secondaryAttackTimer = maxChargeTime + 1f;
        chargeTime = 0f;
        StartSecondaryCooldown();
        DLog.Info("[Greatsword] 차지 시작");
        onChargeStart?.Invoke();
    }

    private void UpdateCharge()
    {
        chargeTime += Time.fixedDeltaTime;
    }

    private void FinishCharge()
    {
        isCharging = false;
        float chargeRatio = Mathf.Clamp01(chargeTime / maxChargeTime);
        float damageMultiplier = Mathf.Lerp(1f, 3f, chargeRatio);
        chargeTime = 0f;

        // 스윙 단계 진입 — StartSecondaryAttack()을 우회해 쿨다운 중복 호출 방지
        // (StartSecondaryCooldown()은 StartCharge()에서 이미 호출됨)
        isSecondaryAttacking = true;
        secondaryAttackTimer = data.secondaryDuration;
        secondaryAttackDirection = transform.forward;

        weaponAnimator?.TriggerAttackSecondary();
        ExecuteMeleeAttack(data.secondaryDamage * damageMultiplier, data.secondaryRadius, data.secondaryAngle, data.secondaryDuration);
        DLog.Info($"[Greatsword] 차지 공격 발동 / 배율: {damageMultiplier:F2}x (차지: {chargeRatio:P0})");
        onChargeFinish?.Invoke();
    }

    private void CancelCharge()
    {
        isCharging = false;
        isSecondaryAttacking = false;
        secondaryAttackTimer = 0f;
        chargeTime = 0f;
        weaponAnimator?.PlayIdle();
        DLog.Info("[Greatsword] 차지 취소");
        onChargeCancel?.Invoke();
    }

    // ── Secondary (차지 공격) ──────────────────

    public override void SecondaryAttack()
    {
        if (!CanSecondaryAttack) return;

        StartCharge();
    }

    public override void SecondaryAttackHeld(float holdTime) { }

    public override void SecondaryAttackRelease(float holdTime)
    {
        if (!isCharging) return;

        FinishCharge();
    }

    // ── Dash (막고 뒤로 스텝) ──────────────────

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;

        if (isCharging)
        {
            CancelCharge();
        }
        else if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            primaryAttackTimer = 0f;
            secondaryAttackTimer = 0f;
            weaponAnimator?.PlayIdle();
            DLog.Info("[Greatsword] 대시 - 공격 취소");
        }

        if (weaponAnimator is GreatSwordWeaponAnimator gsAnimator)
            gsAnimator.ResetCombo();

        StartDash(-direction);
        DLog.Info("[Greatsword] 뒤로 스텝");
    }
}
