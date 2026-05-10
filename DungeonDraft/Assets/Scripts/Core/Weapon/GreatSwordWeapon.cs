using UnityEngine;

public class GreatSwordWeapon : MeleeWeaponBase
{
    // ── 차지 공격 ──────────────────────────────

    [Header("차지 공격")]
    [SerializeField] private float maxChargeTime = 3f;

    [Header("차지 공격 범위 최솟값 (WeaponData.secondary* 가 최댓값)")]
    [SerializeField] private float chargeMinRadius = 1f;
    [SerializeField] private float chargeMinAngle = 15f;

    private float _chargeStartTime;
    private bool isCharging;

    public System.Action onChargeStart;
    public System.Action onChargeFinish;
    public System.Action onChargeCancel;

    // ── 차지 범위 프리뷰 ────────────────────────
    private int _chargePreviewId = -1;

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
            float elapsed = Time.time - _chargeStartTime;
            if (elapsed < maxChargeTime)
                UpdateChargePreview();
            else
                FinishCharge();
        }
    }

    // ── Primary (3단 콤보) ──────────────────────

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        weaponAnimator?.TriggerAttackPrimary();
        StartPrimaryAttack(data.primaryDuration);
        ScheduleMeleeAttack(data.primaryHitDelay, data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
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
        _chargeStartTime = Time.time;
        StartSecondaryCooldown();
        RegisterChargePreview();

        if (weaponAnimator is GreatSwordWeaponAnimator gsAnim)
            gsAnim.TriggerChargeStart();

        DLog.Info("[Greatsword] 차지 시작");
        onChargeStart?.Invoke();
    }

    private void FinishCharge()
    {
        isCharging = false;
        float elapsed = Time.time - _chargeStartTime;
        float chargeRatio = Mathf.Clamp01(elapsed / maxChargeTime);
        float damageMultiplier = Mathf.Lerp(1f, 3f, chargeRatio);
        RemoveChargePreview();

        // 스윙 단계 진입 — StartSecondaryAttack()을 우회해 쿨다운 중복 호출 방지
        // (StartSecondaryCooldown()은 StartCharge()에서 이미 호출됨)
        isSecondaryAttacking = true;
        secondaryAttackTimer = data.secondaryDuration;
        secondaryAttackDirection = transform.forward;

        if (weaponAnimator is GreatSwordWeaponAnimator gsAnim)
            gsAnim.TriggerChargeAttack();
        else
            weaponAnimator?.TriggerAttackSecondary();

        ExecuteMeleeAttack(data.secondaryDamage * damageMultiplier, data.secondaryRadius, data.secondaryAngle, data.secondaryDuration);
        DLog.Combat($"[Greatsword] 차지 공격 발동 / 배율: {damageMultiplier:F2}x (차지: {chargeRatio:P0})");
        onChargeFinish?.Invoke();
    }

    private void CancelCharge()
    {
        isCharging = false;
        isSecondaryAttacking = false;
        secondaryAttackTimer = 0f;
        RemoveChargePreview();
        weaponAnimator?.PlayIdle();
        DLog.Info("[Greatsword] 차지 취소");
        onChargeCancel?.Invoke();
    }

    // ── 차지 범위 프리뷰 내부 메서드 ───────────

    private void RegisterChargePreview()
    {
        RemoveChargePreview();
        var effectData = new AttackEffectData
        {
            type = AttackEffectType.Cone,
            origin = owner.transform.position,
            forward = transform.forward,
            radius = chargeMinRadius,
            angle = chargeMinAngle,
            duration = 9999f
        };
        _chargePreviewId = AttackRangeRenderer.Instance?.Register(effectData) ?? -1;
    }

    private void UpdateChargePreview()
    {
        if (_chargePreviewId < 0 || AttackRangeRenderer.Instance == null) return;
        float elapsed = Time.time - _chargeStartTime;
        float chargeRatio = Mathf.Clamp01(elapsed / maxChargeTime);
        float maxRad = Mathf.Max(chargeMinRadius, data.secondaryRadius);
        float rad = Mathf.Lerp(chargeMinRadius, maxRad, chargeRatio);
        AttackRangeRenderer.Instance.UpdateEffect(
            _chargePreviewId,
            owner.transform.position,
            transform.forward,
            rad
        );
    }

    private void RemoveChargePreview()
    {
        if (_chargePreviewId < 0) return;
        AttackRangeRenderer.Instance?.Unregister(_chargePreviewId);
        _chargePreviewId = -1;
    }

    private void OnDisable()
    {
        RemoveChargePreview();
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
            CancelPendingAttack();
            weaponAnimator?.PlayIdle();
            DLog.Info("[Greatsword] 대시 - 공격 취소");
        }

        if (weaponAnimator is GreatSwordWeaponAnimator gsAnimator)
            gsAnimator.ResetCombo();

        StartDash(-direction);
        DLog.Info("[Greatsword] 뒤로 스텝");
    }
}
