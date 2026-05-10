using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [SerializeField] protected WeaponData data;

    // 소유 엔티티 참조
    protected BaseEntity owner;
    protected IWeaponAnimator weaponAnimator;

    public WeaponData Data => data;

    // 공격 상태 확인 (자식 클래스에서 오버라이드 가능)
    public virtual bool IsPrimaryAttacking => false;
    public virtual bool IsSecondaryAttacking => false;
    public virtual bool CanMoveWhileSecondaryAttacking => false;

    public virtual bool IsBlocking => false;

    public virtual float MoveSpeedMultiplier => 1f;

    public virtual bool TryBlock(Vector3 attackDirection, out float damageMultiplier)
    {
        damageMultiplier = 1f;
        return false;
    }

    protected WeaponAttackSlot primarySlot;
    protected WeaponAttackSlot secondarySlot;

    protected bool CanUsePrimary => primarySlot?.IsReady ?? true;
    protected bool CanUseSecondary => secondarySlot?.IsReady ?? true;
    protected void StartPrimaryCooldown() => primarySlot?.StartCooldown();
    protected void StartSecondaryCooldown() => secondarySlot?.StartCooldown();

    protected void UpdateWeaponCooldowns(float dt)
    {
        primarySlot?.UpdateCooldown(dt);
        secondarySlot?.UpdateCooldown(dt);
    }

    /// <summary>초기화 시 데이터 설정 (프리팹 로드 시 null일 경우 대비)</summary>
    public void SetWeaponData(WeaponData weaponData)
    {
        if (data == null && weaponData != null)
            data = weaponData;
    }

    public void Initialize(BaseEntity owner)
    {
        this.owner = owner;
        if (!TryGetComponent<IWeaponAnimator>(out weaponAnimator))
        {
            weaponAnimator = GetComponentInChildren<IWeaponAnimator>();
            if (weaponAnimator == null)
                DLog.Warning($"[WeaponBase] {gameObject.name} IWeaponAnimator 없음");
        }

        if (data != null)
        {
            primarySlot = new WeaponAttackSlot(data.primaryCooldown);
            secondarySlot = new WeaponAttackSlot(data.secondaryCooldown);
        }

        OnInitialize();
    }

    protected virtual void OnInitialize() { }

    // -- 공격 --

    public abstract void PrimaryAttack();
    public abstract void PrimaryAttackHeld(float holdTime);
    public abstract void PrimaryAttackRelease(float holdTime);

    public abstract void SecondaryAttack();
    public abstract void SecondaryAttackHeld(float holdTime);
    public abstract void SecondaryAttackRelease(float holdTime);

    // -- 대시 --

    public abstract void Dash(Vector2 direction);
}

