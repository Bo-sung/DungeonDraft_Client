using UnityEngine;

[RequireComponent(typeof(IController))]
public class PlayerEntity : BaseEntity
{
    [Header("무기 슬롯")]
    [SerializeField] private WeaponBase[] weaponSlots;
    private int currentWeaponIndex = 0;


    protected override void Awake()
    {
        base.Awake();
        var controller = GetComponent<IController>();
        SetController(controller);

        // 첫 번째 무기 장착
        if (weaponSlots != null && weaponSlots.Length > 0)
            EquipWeapon(weaponSlots[currentWeaponIndex]);
    }

    // ── 이동 ──────────────────────────────────

    protected override void HandleMovement(Vector2 input)
    {
        Vector3 velocity = new Vector3(input.x, 0f, input.y) * MoveSpeed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        characterAnimator?.SetMovement(input);
    }

    // ── 조준 ──────────────────────────────────

    protected override void HandleAim(Vector2 aimDir)
    {
        characterAnimator?.SetAim(aimDir);
        weaponAnimator?.SetAim(aimDir);
    }

    // ── 무기 교체 ─────────────────────────────

    protected override void HandleWeaponSwitch()
    {
        if (weaponSlots == null || weaponSlots.Length <= 1) return;

        // 현재 무기 비활성화
        weaponSlots[currentWeaponIndex].gameObject.SetActive(false);

        // 다음 무기로 전환
        currentWeaponIndex = (currentWeaponIndex + 1) % weaponSlots.Length;

        // 새 무기 활성화 및 장착
        weaponSlots[currentWeaponIndex].gameObject.SetActive(true);
        EquipWeapon(weaponSlots[currentWeaponIndex]);

        Debug.Log($"[PlayerEntity] 무기 교체 → {currentWeapon.Data.weaponName}");
    }

    protected override void Die()
    {
        base.Die();
        Debug.Log("[PlayerEntity] 플레이어 사망");
        // 추후 게임오버 처리 연결
    }
}
