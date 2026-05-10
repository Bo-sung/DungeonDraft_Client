using UnityEngine;

public enum BlockMode { None, DamageReduction, Counter }

[CreateAssetMenu(fileName = "WeaponData", menuName = "DungeonDraft/Weapon/WeaponData")]
public class WeaponData : ScriptableObject
{
    [Header("기본 정보")]
    public int weaponId;
    public string weaponName;
    public string prefabName;
    public WeaponType weaponType;

    [Header("기본 스탯 추가치")]
    public float bonusHp;
    public float bonusAttack;
    public float bonusDefense;
    public float bonusMoveSpeed;
    public float bonusStamina;
    public float bonusMana;
    public float bonusStaminaRegenPerMin;
    public float bonusManaRegenPerMin;
    public int bonusSkillSlot;

    [Header("포인트 배수")]
    [Range(1f, 2f)] public float pointMultiplier = 1f;

    [Header("공격 쿨타임")]
    public float primaryCooldown = 0.8f;
    public float secondaryCooldown = 1.5f;

    [Header("공격 판정 타이밍")]
    public float primaryHitDelay = 0f;
    public float secondaryHitDelay = 0f;

    [Header("기본 공격 (Primary)")]
    public float primaryDamage;
    public float primaryRadius;
    public float primaryAngle;
    public float primaryDuration;

    [Header("보조 공격 (Secondary)")]
    public float secondaryDamage;
    public float secondaryRadius;
    public float secondaryAngle;
    public float secondaryDuration;

    [Header("Projectile Impact")]
    public bool projectileCanPierce;
    public bool projectileCanRicochet;
    public int projectileRicochetLimit = 1;

    [Header("막기 설정")]
    public BlockMode blockMode = BlockMode.None;
    public float blockReductionRate = 0.5f;
    public int blockMaxCount = 3;
    public float blockAngle = 120f;

    [Header("대시")]
    public float dashDistance;
    public float dashDuration;
    public AnimationCurve dashCurve;
    [Tooltip("대시 중 이 반경 내 적 감지 시 중단. 0 = 비활성화")]
    public float dashCollisionRadius = 0.4f;

    [Header("스태미너")]
    public float dashStaminaCost = 1f;
}
