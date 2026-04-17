using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// 게임 데이터 생성기 (Editor 스크립트)
///
/// 설명:
/// - 모든 1회성 게임 데이터를 중앙화해서 생성
/// - Unity 메뉴에서 한 번의 클릭으로 모든 초기 데이터 생성
/// - 무기, 스킬, 발사체, 장판 등 모든 데이터 관리
///
/// 사용:
/// 1. Unity 에디터에서 DungeonDraft > Generate > Initialize All Game Data 클릭
/// 2. Console에서 완료 메시지 확인
/// 3. Resources 폴더에서 생성된 데이터 확인
///
/// 확장:
/// - 새 데이터 필요 시 GenerateXxx() 메서드 추가
/// - GenerateAllData()에서 호출
/// </summary>
public class GameDataGenerator
{
    private const string WeaponFolderPath = "Assets/Resources/Weapons";
    private const string SkillFolderPath = "Assets/Resources/Skills";
    private const string ProjectileFolderPath = "Assets/Resources/Projectiles";
    private const string EffectFolderPath = "Assets/Resources/Effects";
    private const string EntityStatFolderPath = "Assets/Resources/EntityStats";

    [MenuItem("DungeonDraft/Generate/Initialize All Game Data")]
    public static void GenerateAllData()
    {
        Debug.Log("[GameDataGenerator] 게임 데이터 생성 시작...");

        GenerateWeapons();
        GenerateSkills();
        GenerateEntityStats();
        // GenerateProjectilePrefabs();
        // GenerateGroundEffectPrefabs();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[GameDataGenerator] ✅ 모든 게임 데이터 생성 완료!");
    }

    // ===== Weapons =====

    private static void GenerateWeapons()
    {
        Debug.Log("[GameDataGenerator] 무기 데이터 생성 중...");
        EnsureFolder(WeaponFolderPath);

        CreateGreatsword();
        CreateSwordShield();
        CreateSpear();
        CreateBow();

        Debug.Log("[GameDataGenerator] ✓ 무기 데이터 4개 생성 완료");
    }

    private static void CreateGreatsword()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponName = "Greatsword";
        data.weaponType = WeaponType.Greatsword;
        data.bonusHp = 10;
        data.bonusAttack = 15;
        data.bonusDefense = 5;
        data.bonusMoveSpeed = -1;
        data.pointMultiplier = 1.3f;
        data.primaryDamage = 25;
        data.primaryRadius = 3;
        data.primaryAngle = 90;
        data.primaryDuration = 0.8f;
        data.secondaryDamage = 40;
        data.secondaryRadius = 3.5f;
        data.secondaryAngle = 120;
        data.secondaryDuration = 1.2f;
        data.dashDistance = 5;
        data.dashDuration = 0.5f;
        data.dashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        data.dashStaminaCost = 2;
        SaveAsset(data, "Greatsword");
    }

    private static void CreateSwordShield()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponName = "Sword & Shield";
        data.weaponType = WeaponType.SwordShield;
        data.bonusHp = 20;
        data.bonusAttack = 10;
        data.bonusDefense = 12;
        data.pointMultiplier = 1.0f;
        data.primaryDamage = 15;
        data.primaryRadius = 2.5f;
        data.primaryAngle = 60;
        data.primaryDuration = 0.6f;
        data.secondaryDamage = 10;
        data.secondaryRadius = 2;
        data.secondaryAngle = 45;
        data.secondaryDuration = 0.4f;
        data.dashDistance = 6;
        data.dashDuration = 0.4f;
        data.dashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        data.dashStaminaCost = 1.5f;
        SaveAsset(data, "SwordShield");
    }

    private static void CreateSpear()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponName = "Spear";
        data.weaponType = WeaponType.Spear;
        data.bonusHp = 5;
        data.bonusAttack = 12;
        data.bonusDefense = 5;
        data.bonusMoveSpeed = 2;
        data.pointMultiplier = 1.1f;
        data.primaryDamage = 12;
        data.primaryRadius = 2.8f;
        data.primaryAngle = 45;
        data.primaryDuration = 0.4f;
        data.secondaryDamage = 8;
        data.secondaryRadius = 2.5f;
        data.secondaryAngle = 40;
        data.secondaryDuration = 0.3f;
        data.dashDistance = 8;
        data.dashDuration = 0.35f;
        data.dashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        data.dashStaminaCost = 1;
        SaveAsset(data, "Spear");
    }

    private static void CreateBow()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponName = "Bow";
        data.weaponType = WeaponType.Bow;
        data.bonusAttack = 8;
        data.bonusDefense = 2;
        data.bonusMoveSpeed = 1.5f;
        data.bonusStamina = 10;
        data.pointMultiplier = 0.9f;
        data.primaryDamage = 10;
        data.primaryRadius = 0.5f;
        data.primaryDuration = 0.2f;
        data.secondaryDamage = 15;
        data.secondaryRadius = 0.5f;
        data.secondaryDuration = 1.5f;
        data.dashDistance = 7;
        data.dashDuration = 0.3f;
        data.dashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        data.dashStaminaCost = 0.8f;
        SaveAsset(data, "Bow");
    }

    // ===== Skills =====

    private static void GenerateSkills()
    {
        Debug.Log("[GameDataGenerator] 스킬 데이터 생성 중...");
        EnsureFolder(SkillFolderPath);

        CreateFireballSkill();
        CreateBowAttackSkill();
        CreateIceBeamSkill();

        Debug.Log("[GameDataGenerator] ✓ 스킬 데이터 3개 생성 완료");
    }

    private static void CreateFireballSkill()
    {
        var data = new SkillData
        {
            skillId = 1001,
            skillName = "Fireball",
            description = "범위 화염 공격 - 범위 내 모든 적에게 피해",
            category = "Active",
            activeType = "Instant",
            executorType = "FireballExecutor",
            manaCost = 20,
            cooldown = 3f,
            maxTier = 5,
            tierMultipliers = new[] { 1f, 1.2f, 1.5f, 1.8f, 2.2f }
        };

        data.floatParams = new System.Collections.Generic.List<FloatParam>
        {
            new() { key = "damage", value = 20f },
            new() { key = "speed", value = 15f },
            new() { key = "radius", value = 3f },
            new() { key = "lifetime", value = 5f }
        };

        SaveSkillAsset(data, "Fireball");
    }

    private static void CreateBowAttackSkill()
    {
        var data = new SkillData
        {
            skillId = 2001,
            skillName = "Bow Attack",
            description = "화살 발사 - 차지 시간에 따라 속도 증가",
            category = "Active",
            activeType = "Charge",
            executorType = "BowExecutor",
            manaCost = 5,
            cooldown = 1f,
            maxTier = 3,
            tierMultipliers = new[] { 1f, 1.3f, 1.6f }
        };

        data.floatParams = new System.Collections.Generic.List<FloatParam>
        {
            new() { key = "damage", value = 10f },
            new() { key = "speed", value = 15f },
            new() { key = "maxChargeTime", value = 1.5f },
            new() { key = "lifetime", value = 10f }
        };

        SaveSkillAsset(data, "BowAttack");
    }

    private static void CreateIceBeamSkill()
    {
        var data = new SkillData
        {
            skillId = 3001,
            skillName = "Ice Beam",
            description = "냉동 빔 - 지속 범위 피해",
            category = "Active",
            activeType = "Sustain",
            executorType = "SustainExecutor",
            manaCost = 30,
            cooldown = 5f,
            maxTier = 5,
            tierMultipliers = new[] { 1f, 1.2f, 1.5f, 1.8f, 2.2f }
        };

        data.floatParams = new System.Collections.Generic.List<FloatParam>
        {
            new() { key = "damage", value = 5f },
            new() { key = "radius", value = 5f },
            new() { key = "manaPerSecond", value = 10f }
        };

        SaveSkillAsset(data, "IceBeam");
    }

    // ===== Entity Stats =====

    private static void GenerateEntityStats()
    {
        Debug.Log("[GameDataGenerator] 엔티티 스텟 데이터 생성 중...");
        EnsureFolder(EntityStatFolderPath);

        CreatePlayerStats();
        CreateGoblinStats();
        CreateOrcStats();
        CreateTrollStats();
        CreateBossStats();

        Debug.Log("[GameDataGenerator] ✓ 엔티티 스텟 데이터 5개 생성 완료");
    }

    private static void CreatePlayerStats()
    {
        var data = ScriptableObject.CreateInstance<EntityStatData>();
        data.maxHp = 100f;
        data.hpRegenPerMin = 0f;
        data.attack = 10f;
        data.defense = 5f;
        data.moveSpeed = 5f;
        data.maxStamina = 3f;
        data.staminaRegenPerMin = 18f;
        data.maxMana = 100f;
        data.manaRegenPerMin = 10f;
        data.skillSlot = 2;
        SaveEntityStat(data, "Player");
    }

    private static void CreateGoblinStats()
    {
        var data = ScriptableObject.CreateInstance<EntityStatData>();
        data.maxHp = 20f;
        data.hpRegenPerMin = 0f;
        data.attack = 3f;
        data.defense = 1f;
        data.moveSpeed = 3f;
        data.maxStamina = 1f;
        data.staminaRegenPerMin = 5f;
        data.maxMana = 0f;
        data.manaRegenPerMin = 0f;
        data.skillSlot = 0;
        SaveEntityStat(data, "Goblin");
    }

    private static void CreateOrcStats()
    {
        var data = ScriptableObject.CreateInstance<EntityStatData>();
        data.maxHp = 50f;
        data.hpRegenPerMin = 0f;
        data.attack = 8f;
        data.defense = 3f;
        data.moveSpeed = 4f;
        data.maxStamina = 2f;
        data.staminaRegenPerMin = 10f;
        data.maxMana = 0f;
        data.manaRegenPerMin = 0f;
        data.skillSlot = 0;
        SaveEntityStat(data, "Orc");
    }

    private static void CreateTrollStats()
    {
        var data = ScriptableObject.CreateInstance<EntityStatData>();
        data.maxHp = 100f;
        data.hpRegenPerMin = 2f;
        data.attack = 12f;
        data.defense = 6f;
        data.moveSpeed = 3f;
        data.maxStamina = 3f;
        data.staminaRegenPerMin = 15f;
        data.maxMana = 0f;
        data.manaRegenPerMin = 0f;
        data.skillSlot = 0;
        SaveEntityStat(data, "Troll");
    }

    private static void CreateBossStats()
    {
        var data = ScriptableObject.CreateInstance<EntityStatData>();
        data.maxHp = 200f;
        data.hpRegenPerMin = 5f;
        data.attack = 20f;
        data.defense = 10f;
        data.moveSpeed = 3f;
        data.maxStamina = 5f;
        data.staminaRegenPerMin = 20f;
        data.maxMana = 50f;
        data.manaRegenPerMin = 5f;
        data.skillSlot = 3;
        SaveEntityStat(data, "Boss");
    }

    // ===== Projectiles (향후) =====
    // private static void GenerateProjectilePrefabs() { }

    // ===== Effects (향후) =====
    // private static void GenerateGroundEffectPrefabs() { }

    // ===== Utility =====

    private static void EnsureFolder(string folderPath)
    {
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            string[] parts = folderPath.Split('/');
            string parentPath = string.Join("/", parts, 0, parts.Length - 1);
            string folderName = parts[parts.Length - 1];

            if (!AssetDatabase.IsValidFolder(parentPath))
                EnsureFolder(parentPath);

            AssetDatabase.CreateFolder(parentPath, folderName);
        }
    }

    private static void SaveAsset(WeaponData data, string name)
    {
        string path = $"{WeaponFolderPath}/{name}.asset";
        AssetDatabase.CreateAsset(data, path);
    }

    private static void SaveSkillAsset(SkillData data, string name)
    {
        // SkillData는 ScriptableObject가 아니므로 래퍼 사용
        var asset = ScriptableObject.CreateInstance<SkillDataAsset>();
        asset.data = data;
        string path = $"{SkillFolderPath}/{name}.asset";
        AssetDatabase.CreateAsset(asset, path);
    }

    private static void SaveEntityStat(EntityStatData data, string name)
    {
        string path = $"{EntityStatFolderPath}/{name}.asset";
        AssetDatabase.CreateAsset(data, path);
    }
}
