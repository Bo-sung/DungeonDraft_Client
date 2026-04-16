using UnityEngine;

[RequireComponent(typeof(IController))]
public class PlayerEntity : BaseEntity
{
    [Header("무기 슬롯")]
    [SerializeField] private WeaponBase[] weaponSlots;
    private int currentWeaponIndex = 0;

    [Header("기울기")]
    [SerializeField] private float tiltAmount = 10f;
    [SerializeField] private float tiltSpeed = 8f;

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
        UpdateTilt(input);
    }

    // ── 조준 ──────────────────────────────────

    protected override void HandleAim(Vector2 aimDir)
    {
        // ── 이동 (게임플레이) ──────────────────
        if (aimDir != Vector2.zero)
        {
            Vector3 lookDir = new Vector3(aimDir.x, 0f, aimDir.y);
            Quaternion yRotation = Quaternion.LookRotation(lookDir, Vector3.up);
            Quaternion currentTilt = Quaternion.Euler(
                transform.eulerAngles.x, 0f, transform.eulerAngles.z);
            transform.rotation = yRotation * currentTilt;
        }

        // ── 연출 (비주얼) ──────────────────────
    }

    // ── 기울기 ────────────────────────────────

    private void UpdateTilt(Vector2 moveInput)
    {
        Vector3 worldMoveDir = new Vector3(moveInput.x, 0f, moveInput.y);
        Vector3 localMoveDir = transform.InverseTransformDirection(worldMoveDir);

        float tiltX = localMoveDir.z * tiltAmount;
        float tiltZ = -localMoveDir.x * tiltAmount;

        Quaternion yRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        Quaternion tilt = Quaternion.Euler(tiltX, 0f, tiltZ);

        transform.rotation = Quaternion.Lerp(
            transform.rotation, yRotation * tilt, Time.deltaTime * tiltSpeed);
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
