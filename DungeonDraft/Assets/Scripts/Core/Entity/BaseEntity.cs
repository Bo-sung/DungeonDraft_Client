using UnityEngine;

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

        // 대시 (항상 가능, 공격 취소)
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
        }

        // 공격 1
        if (controller.GetAttackPrimaryIsPressed())
        {
            primaryHoldTime = 0f;
            currentWeapon?.PrimaryAttack();
        }
        if (controller.GetAttackPrimaryIsHeld())
        {
            primaryHoldTime += Time.fixedDeltaTime;
            currentWeapon?.PrimaryAttackHeld(primaryHoldTime);
        }
        if (controller.GetAttackPrimaryIsReleased())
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

        // 무기 교체
        if (controller.GetWeaponSwitchIsPressed())
            HandleWeaponSwitch();

        // 스킬
        for (int i = 0; i < 4; i++)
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
            if (controller.GetSkillIsReleased(i))
            {
                skillComponent?.OnSkillReleased(i, skillHoldTimes[i]);
                skillHoldTimes[i] = 0f;
            }
        }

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

        if (currentMana < maxMana)
            currentMana = Mathf.Min(
                currentMana + statSystem.GetStat(StatType.ManaRegen)
                / 60f * Time.fixedDeltaTime, maxMana);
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

    // ── 풀링 지원 ─────────────────────────────

    protected void ResetForPoolBase()
    {
        onDeath = null;
        onHealthChanged = null;

        if (currentWeapon != null)
        {
            statSystem.RemoveModifiersBySource(currentWeapon.Data);
            Destroy(currentWeapon.gameObject);
            currentWeapon = null;
            weaponAnimator = null;
        }

        isDead = false;
        rb.linearVelocity = Vector3.zero;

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
}
