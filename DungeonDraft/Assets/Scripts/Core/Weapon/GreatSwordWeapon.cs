using UnityEngine;

public class GreatSwordWeapon : MeleeWeaponBase
{
    // ── 콤보별 공격 데이터 ──────────────────────

    [System.Serializable]
    public struct ComboAttackData
    {
        public float damage;
        public float radius;
        public float angle;
        public float duration;
    }

    [Header("콤보별 공격 데이터 (비어 있으면 WeaponData fallback)")]
    [SerializeField] private ComboAttackData[] primaryComboAttacks;

    // ── 차지 공격 ──────────────────────────────

    [Header("차지 공격")]
    [SerializeField] private float maxChargeTime = 3f;

    [Header("차지 공격 범위 최솟값 (WeaponData.secondary* 가 최댓값)")]
    [SerializeField] private float chargeMinRadius = 1f;
    [SerializeField] private float chargeMinAngle = 15f;  // 내리치기 = 좁은 전방 콘

    private float chargeTime;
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

        // 애니메이터 콤보 인덱스를 먼저 증가시킨 뒤 읽어서 판정 데이터 선택
        weaponAnimator?.TriggerAttackPrimary();

        int comboIdx = 1;
        if (weaponAnimator is GreatSwordWeaponAnimator gsAnim)
            comboIdx = gsAnim.ComboIndex;

        float dmg = data.primaryDamage;
        float rad = data.primaryRadius;
        float ang = data.primaryAngle;
        float dur = data.primaryDuration;

        if (primaryComboAttacks != null && comboIdx >= 1 && comboIdx <= primaryComboAttacks.Length)
        {
            var cd = primaryComboAttacks[comboIdx - 1];
            if (cd.damage > 0f) dmg = cd.damage;
            if (cd.radius > 0f) rad = cd.radius;
            if (cd.angle > 0f) ang = cd.angle;
            if (cd.duration > 0f) dur = cd.duration;
        }

        StartPrimaryAttack(dur);
        ExecuteMeleeAttack(dmg, rad, ang, dur);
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
        RegisterChargePreview();
        DLog.Info("[Greatsword] 차지 시작");
        onChargeStart?.Invoke();
    }

    private void UpdateCharge()
    {
        chargeTime += Time.fixedDeltaTime;
        UpdateChargePreview();
    }

    private void FinishCharge()
    {
        isCharging = false;
        float chargeRatio = Mathf.Clamp01(chargeTime / maxChargeTime);
        float damageMultiplier = Mathf.Lerp(1f, 3f, chargeRatio);
        chargeTime = 0f;
        RemoveChargePreview();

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
        float chargeRatio = Mathf.Clamp01(chargeTime / maxChargeTime);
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
            weaponAnimator?.PlayIdle();
            DLog.Info("[Greatsword] 대시 - 공격 취소");
        }

        if (weaponAnimator is GreatSwordWeaponAnimator gsAnimator)
            gsAnimator.ResetCombo();

        StartDash(-direction);
        DLog.Info("[Greatsword] 뒤로 스텝");
    }
}
