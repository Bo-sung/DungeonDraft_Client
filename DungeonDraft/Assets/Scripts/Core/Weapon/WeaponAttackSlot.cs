using UnityEngine;

/// <summary>
/// 무기 공격 전용 경량 쿨타임 슬롯 (SkillSlot의 단순화 버전)
/// 마나/티어 없이 쿨타임만 관리
/// </summary>
public class WeaponAttackSlot
{
    private readonly float cooldown;
    private float timer;

    public bool IsReady => timer <= 0f;
    public float CooldownRemaining => timer;
    public float CooldownRatio => cooldown > 0f ? timer / cooldown : 0f;

    public WeaponAttackSlot(float cooldown) => this.cooldown = cooldown;
    public void UpdateCooldown(float dt) => timer = Mathf.Max(0f, timer - dt);
    public void StartCooldown() => timer = cooldown;
    public void Reset() => timer = 0f;
}
