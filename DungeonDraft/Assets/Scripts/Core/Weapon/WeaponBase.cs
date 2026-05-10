using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [SerializeField] protected WeaponData data;

    // ?뚯쑀 ?뷀떚??李몄“
    protected BaseEntity owner;
    protected IWeaponAnimator weaponAnimator;

    public WeaponData Data => data;

    // 怨듦꺽 ?곹깭 ?뺤씤 (?먯떇 ?대옒?ㅼ뿉???ㅻ쾭?쇱씠??媛??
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

    /// <summary>?고??꾩뿉 ?곗씠???ㅼ젙 (?꾨━??濡쒕뱶 ??null??寃쎌슦 ?鍮?</summary>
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
                DLog.Warning($"[WeaponBase] {gameObject.name} IWeaponAnimator ?놁쓬");
        }

        if (data != null)
        {
            primarySlot = new WeaponAttackSlot(data.primaryCooldown);
            secondarySlot = new WeaponAttackSlot(data.secondaryCooldown);
        }

        OnInitialize();
    }

    protected virtual void OnInitialize() { }

    // ?? 怨듦꺽 ??????????????????????????????????

    public abstract void PrimaryAttack();
    public abstract void PrimaryAttackHeld(float holdTime);
    public abstract void PrimaryAttackRelease(float holdTime);

    public abstract void SecondaryAttack();
    public abstract void SecondaryAttackHeld(float holdTime);
    public abstract void SecondaryAttackRelease(float holdTime);

    // ?? ?????????????????????????????????????

    public abstract void Dash(Vector2 direction);
}

