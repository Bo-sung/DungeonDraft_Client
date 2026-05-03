using UnityEngine;
using UnityEngine.InputSystem;

public class AIController : MonoBehaviour, IController, IStateMachine
{
    // ?낅젰 ?곹깭
    private Vector2 moveDir;
    private Vector2 aimDir;
    private bool wantsDash;
    private bool wantsAttackPrimary;
    private bool wantsAttackSecondary;
    private bool wantsWeaponSwitch;
    private readonly bool[] wantsSkill = new bool[4];

    // FSM
    private IState currentState;

    [SerializeField] private string currentStateName;

    // ?몃? 李몄“
    public Transform Target { get; private set; }

    // Target ?명똿
    public void Initialize(Transform target)
    {
        Target = target;
    }

    private void Update()
    {
        currentState?.Execute();
    }

    // ?? IStateMachine ?????????????????????????

    public void ChangeState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();

        currentStateName = currentState?.GetType().Name ?? "None";
        DLog.Info($"[AIController] {gameObject.name} ??{currentStateName}");
    }

    // ?? IController ???????????????????????????

    public Vector2 GetMoveInput() => moveDir;
    public Vector2 GetAimInput() => aimDir;

    public bool GetAttackPrimaryIsPressed()
    {
        if (!wantsAttackPrimary) return false;
        wantsAttackPrimary = false;
        return true;
    }
    public bool GetAttackPrimaryIsHeld() => wantsAttackPrimary;
    public bool GetAttackPrimaryIsReleased() => false;

    public bool GetAttackSecondaryIsPressed()
    {
        if (!wantsAttackSecondary) return false;
        wantsAttackSecondary = false;
        return true;
    }
    public bool GetAttackSecondaryIsHeld() => wantsAttackSecondary;
    public bool GetAttackSecondaryIsReleased() => false;

    public bool GetDashIsPressed()
    {
        if (!wantsDash) return false;
        wantsDash = false;
        return true;
    }

    public bool GetWeaponSwitchIsPressed()
    {
        if (!wantsWeaponSwitch) return false;
        wantsWeaponSwitch = false;
        return true;
    }

    public bool GetSkillIsPressed(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= wantsSkill.Length) return false;
        if (!wantsSkill[slotIndex]) return false;
        wantsSkill[slotIndex] = false;
        return true;
    }
    public bool GetSkillIsHeld(int slotIndex) => false;
    public bool GetSkillIsReleased(int slotIndex) => false;

    // ?? 紐낅졊 硫붿꽌??(State?먯꽌 ?몄텧) ??????????

    public void SetMoveDirection(Vector2 dir) => moveDir = dir;
    public void SetAimDirection(Vector2 dir) => aimDir = dir;
    public void TriggerDash() => wantsDash = true;
    public void TriggerAttackPrimary() => wantsAttackPrimary = true;
    public void TriggerAttackSecondary() => wantsAttackSecondary = true;
    public void TriggerSkill(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < wantsSkill.Length)
            wantsSkill[slotIndex] = true;
    }
}

