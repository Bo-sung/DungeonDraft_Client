using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [SerializeField] protected WeaponData data;

    // 소유 엔티티 참조
    protected BaseEntity owner;
    protected IWeaponAnimator weaponAnimator;

    public WeaponData Data => data;

    public void Initialize(BaseEntity owner)
    {
        this.owner = owner;
        if (!TryGetComponent<IWeaponAnimator>(out weaponAnimator))
        {
            weaponAnimator = GetComponentInChildren<IWeaponAnimator>();
            if (weaponAnimator == null)
                Debug.LogWarning($"[WeaponBase] {gameObject.name} IWeaponAnimator 없음");
        }
        OnInitialize();
    }

    protected virtual void OnInitialize() { }

    // ── 공격 ──────────────────────────────────

    public abstract void PrimaryAttack();
    public abstract void PrimaryAttackHeld(float holdTime);
    public abstract void PrimaryAttackRelease(float holdTime);

    public abstract void SecondaryAttack();
    public abstract void SecondaryAttackHeld(float holdTime);
    public abstract void SecondaryAttackRelease(float holdTime);

    // ── 대시 ──────────────────────────────────

    public abstract void Dash(Vector2 direction);
}
