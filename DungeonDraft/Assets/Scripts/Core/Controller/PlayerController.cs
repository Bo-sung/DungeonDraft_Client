using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, IController
{
    private PlayerInputActions actions;
    private bool isGamepad;
    private bool dashPending;
    private bool weaponSwitchPending;
    private bool primaryAttackPending;
    private bool secondaryAttackPending;

    private void Awake()
    {
        actions = new PlayerInputActions();
        DLog.Info("[PlayerController] PlayerInputActions created");
    }

    private void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.Dash.performed += ctx => dashPending = true;
        actions.Player.WeaponSwitch.performed += ctx => weaponSwitchPending = true;
        actions.Player.AttackPrimary.performed += ctx => primaryAttackPending = true;
        actions.Player.AttackSecondary.performed += ctx => secondaryAttackPending = true;
        InputSystem.onActionChange += OnActionChange;
        DLog.Info("[PlayerController] OnEnable - PlayerController enabled and actions initialized");
    }

    private void OnDisable()
    {
        actions.Player.Disable();
        InputSystem.onActionChange -= OnActionChange;
    }

    private void OnActionChange(object obj, InputActionChange change)
    {
        if (change != InputActionChange.ActionPerformed) return;

        var action = obj as InputAction;
        var device = action?.activeControl?.device;
        if (device == null) return;

        isGamepad = device is Gamepad;
    }

    // 이동 (XZ 평면)
    public Vector2 GetMoveInput()
    {
        Vector2 input = actions.Player.Move.ReadValue<Vector2>();
        //DLog.Verbose($"[PlayerController] Move input (raw): {input}");

        if (input == Vector2.zero) return Vector2.zero;

        if (Camera.main == null)
        {
            DLog.Warning("[PlayerController] Camera.main is null!");
            return Vector2.zero;
        }

        Transform cam = Camera.main.transform;

        Vector3 forward = cam.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = cam.right;
        right.y = 0f;
        right.Normalize();

        Vector3 moveDir = forward * input.y + right * input.x;
        return new Vector2(moveDir.x, moveDir.z).normalized;
    }

    /// <summary>
    /// 조준 (XZ 평면 방향 벡터로 반환)
    /// </summary>
    /// <returns></returns>
    public Vector2 GetAimInput()
    {
        if (isGamepad)
        {
            Vector2 stick = actions.Player.Aim.ReadValue<Vector2>();
            if (stick.magnitude <= 0.1f) return Vector2.zero;

            //DLog.Verbose($"[Input] Aim (Gamepad): {stick}");

            // 스틱 입력도 카메라 기준으로 변환
            Transform cam = Camera.main.transform;

            Vector3 forward = cam.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = cam.right;
            right.y = 0f;
            right.Normalize();

            Vector3 aimDir = forward * stick.y + right * stick.x;
            return new Vector2(aimDir.x, aimDir.z).normalized;
        }

        // 마우스: 스크린 좌표 → XZ 평면 교차점 → 엔티티 기준 방향
        Vector2 screenPos = Mouse.current.position.ReadValue();
        //DLog.Verbose($"[Input] Aim (Mouse): {screenPos}");
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(screenPos.x, screenPos.y, 0f));

        Plane groundPlane = new Plane(Vector3.up, transform.position); // 엔티티 높이 기준
        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 worldPos = ray.GetPoint(enter);
            Vector3 dir = worldPos - transform.position;
            dir.y = 0f;
            return new Vector2(dir.x, dir.z).normalized;
        }

        return Vector2.zero;
    }

    // 공격 1
    public bool GetAttackPrimaryIsPressed()
    {
        if (primaryAttackPending)
        {
            primaryAttackPending = false;
            //DLog.Verbose("[Input] Attack Primary: Pressed");
            return true;
        }
        return false;
    }

    public bool GetAttackPrimaryIsHeld()
    {
        if (actions.Player.AttackPrimary.IsPressed())
        {
            //DLog.Verbose("[Input] Attack Primary: Held");
            return true;
        }
        return false;
    }

    public bool GetAttackPrimaryIsReleased()
    {
        if (actions.Player.AttackPrimary.WasReleasedThisFrame())
        {
            //DLog.Verbose("[Input] Attack Primary: Released");
            return true;
        }
        return false;
    }

    // 공격 2
    public bool GetAttackSecondaryIsPressed()
    {
        if (secondaryAttackPending)
        {
            secondaryAttackPending = false;
            //DLog.Verbose("[Input] Attack Secondary: Pressed");
            return true;
        }
        return false;
    }

    public bool GetAttackSecondaryIsHeld()
    {
        if (actions.Player.AttackSecondary.IsPressed())
        {
            //DLog.Verbose("[Input] Attack Secondary: Held");
            return true;
        }
        return false;
    }

    public bool GetAttackSecondaryIsReleased()
    {
        if (actions.Player.AttackSecondary.WasReleasedThisFrame())
        {
            //DLog.Verbose("[Input] Attack Secondary: Released");
            return true;
        }
        return false;
    }

    // 대시
    public bool GetDashIsPressed()
    {
        if (!dashPending) return false;
        dashPending = false;
        //DLog.Verbose("[Input] Dash: Pressed");
        return true;
    }

    // 무기 교체
    public bool GetWeaponSwitchIsPressed()
    {
        if (!weaponSwitchPending) return false;
        weaponSwitchPending = false;
        //DLog.Verbose("[Input] Weapon Switch: Pressed");
        return true;
    }

    // 스킬
    public bool GetSkillIsPressed(int slotIndex)
    {
        if (GetSkillAction(slotIndex)?.WasPressedThisFrame() ?? false)
        {
            //DLog.Verbose($"[Input] Skill {slotIndex}: Pressed");
            return true;
        }
        return false;
    }

    public bool GetSkillIsHeld(int slotIndex)
    {
        if (GetSkillAction(slotIndex)?.IsPressed() ?? false)
        {
            //DLog.Verbose($"[Input] Skill {slotIndex}: Held");
            return true;
        }
        return false;
    }

    public bool GetSkillIsReleased(int slotIndex)
    {
        if (GetSkillAction(slotIndex)?.WasReleasedThisFrame() ?? false)
        {
            //DLog.Verbose($"[Input] Skill {slotIndex}: Released");
            return true;
        }
        return false;
    }

    private InputAction GetSkillAction(int slotIndex) => slotIndex switch
    {
        0 => actions.Player.Skill1,
        1 => actions.Player.Skill2,
        2 => actions.Player.Skill3,
        3 => actions.Player.Skill4,
        _ => null
    };
}
