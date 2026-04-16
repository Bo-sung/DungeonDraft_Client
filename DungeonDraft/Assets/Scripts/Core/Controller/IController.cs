using UnityEngine;

public interface IController
{
    // 이동
    Vector2 GetMoveInput();

    // 조준
    Vector2 GetAimInput();

    // 공격 1
    bool GetAttackPrimaryIsPressed();
    bool GetAttackPrimaryIsHeld();
    bool GetAttackPrimaryIsReleased();

    // 공격 2
    bool GetAttackSecondaryIsPressed();
    bool GetAttackSecondaryIsHeld();
    bool GetAttackSecondaryIsReleased();

    // 회피 (direction 계산은 호출부에서 GetMoveInput 기반으로 처리)
    bool GetDashIsPressed();

    // 무기 교체
    bool GetWeaponSwitchIsPressed();

    // 스킬 (slotIndex: 0~3)
    bool GetSkillIsPressed(int slotIndex);
    bool GetSkillIsHeld(int slotIndex);
    bool GetSkillIsReleased(int slotIndex);
}
