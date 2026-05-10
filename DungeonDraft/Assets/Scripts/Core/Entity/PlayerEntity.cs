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
        if (controller == null)
            DLog.Error($"[PlayerEntity] {gameObject.name} - PlayerController not found! Player will not respond to input.");
        SetController(controller);
    }

    // ── 이동 ──────────────────────────────────

    protected override void HandleMovement(Vector2 input)
    {
        float speedMult = currentWeapon?.MoveSpeedMultiplier ?? 1f;
        Vector3 velocity = new Vector3(input.x, 0f, input.y) * MoveSpeed * speedMult;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        characterAnimator?.SetMovement(input * speedMult);
    }

    // ── 조준 ──────────────────────────────────

    protected override void HandleAim(Vector2 aimDir)
    {
        // 조준 방향으로 플레이어 회전
        if (aimDir != Vector2.zero)
        {
            Vector3 aimDir3D = new Vector3(aimDir.x, 0f, aimDir.y).normalized;
            transform.rotation = Quaternion.LookRotation(aimDir3D);
        }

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

        DLog.Info($"[PlayerEntity] 무기 교체 → {currentWeapon.Data.weaponName}");
    }

    protected override void Die()
    {
        base.Die();
        DLog.Info("[PlayerEntity] 플레이어 사망");
        // MinionEntity가 PlayerEntity를 상속받아 Die()를 호출할 수 있으므로
        // gameObject.name이나 layer로 실제 플레이어인지 확인
        if (gameObject.CompareTag("Player") || gameObject.layer == LayerMask.NameToLayer(GameConstants.LAYER_TEAM1))
        {
            GameFlowManager.Instance?.OnGamePlayerDead();
        }
    }
}
