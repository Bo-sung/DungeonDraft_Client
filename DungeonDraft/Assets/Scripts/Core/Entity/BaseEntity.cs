using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public abstract class BaseEntity : MonoBehaviour, IDamageable
{
    public event System.Action onDeath;
    public event System.Action<float, float> onHealthChanged;
    [Header("컴포넌트")]
    [SerializeField] protected Rigidbody rb;
    [SerializeField] protected Collider col;
    // 무기 메시 장착될 트렌스폼
    [SerializeField] protected Transform weaponMountPoint;

    protected ICharacterAnimator characterAnimator;
    protected IWeaponAnimator weaponAnimator;

    [Header("스탯 데이터")]
    [SerializeField] private EntityStatData statData;

    // 스탯 시스템
    protected readonly StatSystem statSystem = new();

    // 런타임 현재값
    protected float currentHp;
    protected float currentStamina;
    protected float currentMana;

    // 스킬 슬롯 (별도 int 관리)
    protected int skillSlot;

    protected bool isDead;

    // 상태 이상 (CC)
    private bool isStunned;
    private Coroutine stunCoroutine;

    // 대시 충돌 감지
    private bool isDashingInternal;
    private float dashEndTime;
    private LayerMask dashTargetLayer;
    private readonly HashSet<int> dashHitIds = new();
    public event System.Action<Collider[]> OnDashCollision;

    // 마나 지속 소모
    private Dictionary<string, float> manaConsumptionSources = new();

    // 컨트롤러 / 무기 / 스킬
    private IController controller;
    protected WeaponBase currentWeapon;
    private SkillComponent skillComponent;

    // 차지 시간
    private float primaryHoldTime;
    private float secondaryHoldTime;
    private float[] skillHoldTimes = new float[4];

    private const float DefenseK = 100f;
    private const float MaxDamageReduction = 0.75f;

    public void SetStatData(EntityStatData data)
    {
        statData = data;
    }

    protected virtual void Awake()
    {
        // Rigidbody 고정 설정 (탑뷰 게임)
        // Y축 위치 고정 (중력만 적용되도록), X/Z축 회전 고정
        rb.constraints = RigidbodyConstraints.FreezePositionY
                       | RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationZ;

        CacheAnimators();
        skillComponent = GetComponent<SkillComponent>();
        if (skillComponent == null)
            DLog.Warning($"[BaseEntity] {gameObject.name} - SkillComponent not found!");
        else
            DLog.Info($"[BaseEntity] {gameObject.name} - SkillComponent found");

        // 대시 충돌 감지를 위한 타겟 레이어 캐싱
        dashTargetLayer = GameConstants.GetTargetLayerForOwner(gameObject.layer);

        InitStats();
    }

    private void CacheAnimators()
    {
        if(!TryGetComponent<ICharacterAnimator>(out characterAnimator))
        {
            characterAnimator = GetComponentInChildren<ICharacterAnimator>();
            if (characterAnimator == null)
                DLog.Warning($"[BaseEntity] {gameObject.name} ICharacterAnimator 없음");
        }
    }

    // ── 스탯 초기화 ───────────────────────────

    private void InitStats()
    {
        if (statData == null)
        {
            DLog.Warning($"[BaseEntity] {gameObject.name} statData 없음");
            return;
        }

        statSystem.SetBaseStat(StatType.MaxHp, statData.maxHp);
        statSystem.SetBaseStat(StatType.HpRegen, statData.hpRegenPerMin);
        statSystem.SetBaseStat(StatType.Attack, statData.attack);
        statSystem.SetBaseStat(StatType.Defense, statData.defense);
        statSystem.SetBaseStat(StatType.MoveSpeed, statData.moveSpeed);
        statSystem.SetBaseStat(StatType.MaxStamina, statData.maxStamina);
        statSystem.SetBaseStat(StatType.StaminaRegen, statData.staminaRegenPerMin);
        statSystem.SetBaseStat(StatType.MaxMana, statData.maxMana);
        statSystem.SetBaseStat(StatType.ManaRegen, statData.manaRegenPerMin);

        skillSlot = statData.skillSlot;
        currentHp = statSystem.GetStat(StatType.MaxHp);
        currentStamina = statSystem.GetStat(StatType.MaxStamina);
        currentMana = statSystem.GetStat(StatType.MaxMana);
    }

    // ── 무기 장착 ─────────────────────────────

    public void EquipWeapon(WeaponBase weapon)
    {
        if (currentWeapon != null)
            statSystem.RemoveModifiersBySource(currentWeapon.Data);

        currentWeapon = weapon;
        currentWeapon.transform.SetParent(weaponMountPoint, false);
        currentWeapon.Initialize(this);
        weaponAnimator = weapon.GetComponent<IWeaponAnimator>();
        if (weaponAnimator == null)
            weaponAnimator = weapon.GetComponentInChildren<IWeaponAnimator>();

        ApplyWeaponStats(weapon.Data);

        skillSlot = statData.skillSlot + weapon.Data.bonusSkillSlot;

        currentHp = Mathf.Min(currentHp, statSystem.GetStat(StatType.MaxHp));
        currentStamina = Mathf.Min(currentStamina, statSystem.GetStat(StatType.MaxStamina));
        currentMana = Mathf.Min(currentMana, statSystem.GetStat(StatType.MaxMana));

        OnWeaponEquipped(weapon);

        DLog.Info($"[BaseEntity] {gameObject.name} 무기 장착 / " +
                  $"{weapon.Data.weaponName} / 스킬슬롯:{skillSlot}");
    }

    private void ApplyWeaponStats(WeaponData data)
    {
        float m = data.pointMultiplier;

        void AddIfNotZero(StatType type, float value)
        {
            if (value == 0f) return;
            statSystem.AddModifier(
                new StatModifier(type, value * m, ModifierType.Flat, data));
        }

        AddIfNotZero(StatType.MaxHp, data.bonusHp);
        AddIfNotZero(StatType.Attack, data.bonusAttack);
        AddIfNotZero(StatType.Defense, data.bonusDefense);
        AddIfNotZero(StatType.MoveSpeed, data.bonusMoveSpeed);
        AddIfNotZero(StatType.MaxStamina, data.bonusStamina);
        AddIfNotZero(StatType.MaxMana, data.bonusMana);
        AddIfNotZero(StatType.StaminaRegen, data.bonusStaminaRegenPerMin);
        AddIfNotZero(StatType.ManaRegen, data.bonusManaRegenPerMin);
    }

    protected virtual void OnWeaponEquipped(WeaponBase weapon)
    {
        CacheAnimators();
    }

    // ── 컨트롤러 ──────────────────────────────

    public void SetController(IController controller)
    {
        this.controller = controller;
        DLog.Info($"[BaseEntity] {gameObject.name} SetController called: {(controller != null ? "Success" : "FAILED - controller is null")}");
    }

    // ── Update ────────────────────────────────

    protected virtual void Update()
    {
        if (isDead) return;
        statSystem.UpdateModifiers(Time.deltaTime);
    }

    // ── FixedUpdate ───────────────────────────

    protected virtual void FixedUpdate()
    {
        if (isDead) return;

        if (controller == null)
        {
            DLog.Warning($"[BaseEntity] {gameObject.name} - Controller is null in FixedUpdate!");
            return;
        }

        // 공격 중 이동 제한 처리
        Vector2 moveInput = controller.GetMoveInput();

        // 기절 중 이동 입력 무시
        if (isStunned)
            moveInput = Vector2.zero;

        if (currentWeapon != null)
        {
            // 공격1 중: 이동 불가
            if (currentWeapon.IsPrimaryAttacking)
                moveInput = Vector2.zero;
            // 공격2 중: 무기별로 결정
            else if (currentWeapon.IsSecondaryAttacking && !currentWeapon.CanMoveWhileSecondaryAttacking)
                moveInput = Vector2.zero;
        }

        HandleMovement(moveInput);
        HandleAim(controller.GetAimInput());

        // 기절 중에는 모든 액션 입력 차단
        if (!isStunned)
        {
            // 대시 (공격 취소)
            if (controller.GetDashIsPressed())
            {
                Vector2 dashDir = controller.GetMoveInput().normalized;
                if (dashDir == Vector2.zero)
                    dashDir = new Vector2(transform.forward.x, transform.forward.z);

                // 대시 시 공격 상태 초기화
                if (currentWeapon is MeleeWeaponBase meleeWeapon)
                {
                    if (meleeWeapon.IsPrimaryAttacking || meleeWeapon.IsSecondaryAttacking)
                    {
                        // 무기 애니메이터도 리셋
                        weaponAnimator?.PlayIdle();
                    }
                }

                currentWeapon?.Dash(dashDir);

                // 대시 충돌 감지 추적 시작
                isDashingInternal = true;
                dashEndTime = Time.time + (currentWeapon?.Data.dashDuration ?? 0.3f);
                dashHitIds.Clear();
            }

            // 공격 1 (차지 중이면 차단)
            if (controller.GetAttackPrimaryIsPressed() && !(currentWeapon?.IsSecondaryAttacking ?? false))
            {
                primaryHoldTime = 0f;
                currentWeapon?.PrimaryAttack();
            }
            if (controller.GetAttackPrimaryIsHeld() && !(currentWeapon?.IsSecondaryAttacking ?? false))
            {
                primaryHoldTime += Time.fixedDeltaTime;
                currentWeapon?.PrimaryAttackHeld(primaryHoldTime);
            }
            if (controller.GetAttackPrimaryIsReleased() && !(currentWeapon?.IsSecondaryAttacking ?? false))
            {
                currentWeapon?.PrimaryAttackRelease(primaryHoldTime);
                primaryHoldTime = 0f;
            }

            // 공격 2
            if (controller.GetAttackSecondaryIsPressed())
            {
                secondaryHoldTime = 0f;
                currentWeapon?.SecondaryAttack();
            }
            if (controller.GetAttackSecondaryIsHeld())
            {
                secondaryHoldTime += Time.fixedDeltaTime;
                currentWeapon?.SecondaryAttackHeld(secondaryHoldTime);
            }
            if (controller.GetAttackSecondaryIsReleased())
            {
                currentWeapon?.SecondaryAttackRelease(secondaryHoldTime);
                secondaryHoldTime = 0f;
            }

            // 무기 교체 (우클릭 차지 중이면 차단)
            if (controller.GetWeaponSwitchIsPressed() && !(currentWeapon?.IsSecondaryAttacking ?? false))
                HandleWeaponSwitch();

            // 스킬 (우클릭 차지 중이면 차단)
            bool isChargingSecondary = currentWeapon?.IsSecondaryAttacking ?? false;
            for (int i = 0; i < 4; i++)
            {
                if (!isChargingSecondary)
                {
                    if (controller.GetSkillIsPressed(i))
                    {
                        skillHoldTimes[i] = 0f;
                        skillComponent?.OnSkillPressed(i);
                    }
                    if (controller.GetSkillIsHeld(i))
                    {
                        skillHoldTimes[i] += Time.fixedDeltaTime;
                        skillComponent?.OnSkillHeld(i, skillHoldTimes[i]);
                    }
                }
                if (controller.GetSkillIsReleased(i) && !isChargingSecondary)
                {
                    skillComponent?.OnSkillReleased(i, skillHoldTimes[i]);
                    skillHoldTimes[i] = 0f;
                }
            }
        }

        UpdateDashCollision();
        RegenStats();
    }

    // ── 스탯 재생 ─────────────────────────────

    private void RegenStats()
    {
        float maxHp = statSystem.GetStat(StatType.MaxHp);
        float maxStamina = statSystem.GetStat(StatType.MaxStamina);
        float maxMana = statSystem.GetStat(StatType.MaxMana);

        float prevHp = currentHp;

        if (currentHp < maxHp)
            currentHp = Mathf.Min(
                currentHp + statSystem.GetStat(StatType.HpRegen)
                / 60f * Time.fixedDeltaTime, maxHp);

        if (Mathf.Abs(currentHp - prevHp) >= 0.01f)
            onHealthChanged?.Invoke(currentHp, maxHp);

        if (currentStamina < maxStamina)
            currentStamina = Mathf.Min(
                currentStamina + statSystem.GetStat(StatType.StaminaRegen)
                / 60f * Time.fixedDeltaTime, maxStamina);

        // 마나: 재생 + 지속 소모
        float manaRegen = statSystem.GetStat(StatType.ManaRegen) / 60f * Time.fixedDeltaTime;
        float manaConsumption = GetTotalManaConsumption() * Time.fixedDeltaTime;
        currentMana = Mathf.Clamp(currentMana + manaRegen - manaConsumption, 0f, maxMana);
    }

    // ── IDamageable ───────────────────────────

    public virtual void TakeDamage(float damage, Vector3 attackOrigin = default)
    {
        if (isDead) return;

        // 방패 방향 막기 체크
        if (attackOrigin != default && currentWeapon != null && currentWeapon.IsBlocking)
        {
            Vector3 attackDir = (transform.position - attackOrigin).normalized;
            if (currentWeapon.TryBlock(attackDir, out float damageMultiplier))
            {
                damage *= damageMultiplier;
                if (damage <= 0f) return;
            }
        }

        float defense = statSystem.GetStat(StatType.Defense);
        float reductionRate = Mathf.Min(
            defense / (defense + DefenseK), MaxDamageReduction);
        float finalDamage = damage * (1f - reductionRate);

        currentHp = Mathf.Max(0f, currentHp - finalDamage);
        DLog.Info($"[{gameObject.name}] 피격 / 입력:{damage:F1} " +
                  $"감소율:{reductionRate:P0} 최종:{finalDamage:F1} " +
                  $"남은HP:{currentHp:F1}");

        onHealthChanged?.Invoke(currentHp, MaxHp);
        characterAnimator?.TriggerHit();

        if (currentHp <= 0f)
            Die();
    }

    public void TakeDamage(DamageContext context)
    {
        TakeDamage(context.damage, context.attackOrigin);
        if (isDead) return;

        if (context.knockbackForce > 0f)
            ApplyKnockback(context.attackOrigin, context.knockbackForce);

        if (context.stunDuration > 0f)
            ApplyStun(context.stunDuration);
    }

    private void ApplyKnockback(Vector3 origin, float force)
    {
        Vector3 dir = (origin == default) ? -transform.forward : (transform.position - origin).normalized;
        rb.AddForce(dir * force, ForceMode.Impulse);
    }

    private void ApplyStun(float duration)
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        if (stunCoroutine != null)
            StopCoroutine(stunCoroutine);
        stunCoroutine = StartCoroutine(StunRoutine(duration));
    }

    private System.Collections.IEnumerator StunRoutine(float duration)
    {
        isStunned = true;
        DLog.Info($"[{gameObject.name}] 기절 시작 ({duration:F2}s)");
        yield return new WaitForSeconds(duration);
        isStunned = false;
        stunCoroutine = null;
    }

    public void ApplySlow(float reductionPercent, float duration, object source = null)
    {
        var mod = new StatModifier(StatType.MoveSpeed, reductionPercent,
                                   ModifierType.Percent, source ?? this, duration);
        statSystem.AddModifier(mod);
        DLog.Info($"[{gameObject.name}] 둔화 적용 ({reductionPercent:P0}, {duration:F2}s)");
    }

    private void UpdateDashCollision()
    {
        if (!isDashingInternal) return;
        if (Time.time >= dashEndTime)
        {
            isDashingInternal = false;
            return;
        }

        float radius = currentWeapon?.Data.dashCollisionRadius ?? 0f;
        if (radius <= 0f) return;

        Vector3 center = transform.position + transform.forward * radius;
        Collider[] hits = Physics.OverlapSphere(center, radius, dashTargetLayer);
        if (hits.Length == 0) return;

        var newHits = System.Array.FindAll(hits, h => dashHitIds.Add(h.GetInstanceID()));
        if (newHits.Length > 0)
        {
            DLog.Info($"[{gameObject.name}] 대시 충돌 감지: {newHits.Length}개 대상");
            OnDashCollision?.Invoke(newHits);
        }
    }

    protected virtual void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector3.zero;
        characterAnimator?.TriggerDeath();
        onDeath?.Invoke();
        DLog.Info($"[{gameObject.name}] 사망");
    }

    // ── 자원 소모 ─────────────────────────────

    public bool ConsumeStamina(float amount)
    {
        if (currentStamina < amount) return false;
        currentStamina -= amount;
        return true;
    }

    public bool ConsumeMana(float amount)
    {
        if (currentMana < amount) return false;
        currentMana -= amount;
        return true;
    }

    // ── 마나 지속 소모 ────────────────────────

    public void AddManaConsumption(float manaPerSecond, string sourceId)
    {
        if (string.IsNullOrEmpty(sourceId))
        {
            DLog.Warning("[BaseEntity] AddManaConsumption: sourceId가 비어있음");
            return;
        }
        manaConsumptionSources[sourceId] = manaPerSecond;
        DLog.Info($"[{gameObject.name}] 마나 소모 시작: {sourceId} ({manaPerSecond}/s)");
    }

    public void RemoveManaConsumption(string sourceId)
    {
        if (manaConsumptionSources.Remove(sourceId))
            DLog.Info($"[{gameObject.name}] 마나 소모 종료: {sourceId}");
    }

    public float GetTotalManaConsumption()
    {
        float total = 0f;
        foreach (var consumption in manaConsumptionSources.Values)
            total += consumption;
        return total;
    }

    // ── 풀링 지원 ─────────────────────────────

    protected void ResetForPoolBase()
    {
        onDeath = null;
        onHealthChanged = null;
        OnDashCollision = null;

        if (currentWeapon != null)
        {
            statSystem.RemoveModifiersBySource(currentWeapon.Data);
            Destroy(currentWeapon.gameObject);
            currentWeapon = null;
            weaponAnimator = null;
        }

        isDead = false;
        rb.linearVelocity = Vector3.zero;

        isStunned = false;
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
            stunCoroutine = null;
        }

        isDashingInternal = false;
        dashHitIds.Clear();

        manaConsumptionSources.Clear();

        currentHp = MaxHp;
        currentStamina = MaxStamina;
        currentMana = MaxMana;
    }

    // ── 추상/가상 메서드 ──────────────────────

    protected abstract void HandleMovement(Vector2 input);
    protected abstract void HandleAim(Vector2 aimInput);

    protected virtual void HandleWeaponSwitch() { }

    // ── 프로퍼티 ──────────────────────────────

    public bool IsDead => isDead;
    public float CurrentHp => currentHp;
    public float MaxHp => statSystem.GetStat(StatType.MaxHp);
    public float Attack => statSystem.GetStat(StatType.Attack);
    public float Defense => statSystem.GetStat(StatType.Defense);
    public float MoveSpeed => statSystem.GetStat(StatType.MoveSpeed);
    public float CurrentStamina => currentStamina;
    public float MaxStamina => statSystem.GetStat(StatType.MaxStamina);
    public float CurrentMana => currentMana;
    public float MaxMana => statSystem.GetStat(StatType.MaxMana);
    public int SkillSlot => skillSlot;
    public StatSystem StatSystem => statSystem;
    public bool IsStunned => isStunned;
    public bool IsDashing => isDashingInternal;
}
