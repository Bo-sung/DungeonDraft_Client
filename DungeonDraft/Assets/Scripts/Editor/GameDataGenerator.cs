using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;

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
    private const System.Reflection.BindingFlags PrivateFlags =
        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

    // ===== 메인 메뉴 =====

    [MenuItem("DungeonDraft/Generate/All")]
    public static void GenerateAllData()
    {
        DLog.Info("[GameDataGenerator] 게임 데이터 생성 시작...");

        GenerateWeaponData();
        GenerateWeaponPrefabs();
        GenerateSkillData();
        GenerateEntityStatData();
        GenerateWeaponTable();
        GenerateSkillTable();
        GenerateEntityStatTable();
        GenerateEnemyTable();
        GenerateStageTable();
        GenerateProjectilePrefabs();
        GenerateGroundEffectPrefabs();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        DLog.Info("[GameDataGenerator] ✅ 모든 게임 데이터 생성 완료!");
    }

    // ===== Data 메뉴 =====

    [MenuItem("DungeonDraft/Generate/Data/Weapons")]
    public static void GenerateWeaponDataOnly() => ExecuteGeneration("무기 데이터", GenerateWeaponData);

    [MenuItem("DungeonDraft/Generate/Data/Skills")]
    public static void GenerateSkillDataOnly() => ExecuteGeneration("스킬 데이터", GenerateSkillData);

    [MenuItem("DungeonDraft/Generate/Data/Entity Stats")]
    public static void GenerateEntityStatDataOnly() => ExecuteGeneration("엔티티 스탯 데이터", GenerateEntityStatData);

    // ===== Table 메뉴 =====

    [MenuItem("DungeonDraft/Generate/Table/Weapon Table")]
    public static void GenerateWeaponTableOnly() => ExecuteGeneration("WeaponTable", GenerateWeaponTable);

    [MenuItem("DungeonDraft/Generate/Table/Skill Table")]
    public static void GenerateSkillTableOnly() => ExecuteGeneration("SkillTable", GenerateSkillTable);

    [MenuItem("DungeonDraft/Generate/Table/Entity Stats Table")]
    public static void GenerateEntityStatTableOnly() => ExecuteGeneration("EntityStatsTable", GenerateEntityStatTable);

    [MenuItem("DungeonDraft/Generate/Table/Enemy Table")]
    public static void GenerateEnemyTableOnly() => ExecuteGeneration("EnemyTable", GenerateEnemyTable);

    [MenuItem("DungeonDraft/Generate/Table/Stage Table")]
    public static void GenerateStageTableOnly() => ExecuteGeneration("StageTable", GenerateStageTable);

    // ===== Weapons =====

    private static void GenerateWeaponData()
    {
        EnsureFolder(GameConstants.FOLDER_WEAPONS_ELEMENTS);
        CreateGreatsword();
        CreateSwordShield();
        CreateKatana();
        CreateSpear();
        CreateBow();
        CreatePistolShield();
    }

    private static void GenerateWeaponTable()
    {
        CreateWeaponTable();
    }

    private static void CreateGreatsword()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponId = 1;
        data.weaponName = "Greatsword";
        data.prefabName = "Greatsword";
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
        data.primaryCooldown = 1.0f;
        data.secondaryCooldown = 1.5f;
        SaveAsset(data, "Greatsword");
    }

    private static void CreateSwordShield()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponId = 2;
        data.weaponName = "Sword & Shield";
        data.prefabName = "SwordShield";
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
        data.primaryCooldown = 0.8f;
        data.secondaryCooldown = 0.6f;
        data.blockMode = BlockMode.DamageReduction;
        data.blockReductionRate = 0.5f;
        data.blockAngle = 120f;
        SaveAsset(data, "SwordShield");
    }

    private static void CreateKatana()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponId = 3;
        data.weaponName = "Katana";
        data.prefabName = "Katana";
        data.weaponType = WeaponType.Katana;
        data.bonusHp = 5;
        data.bonusAttack = 20;
        data.bonusDefense = 2;
        data.bonusMoveSpeed = 3;
        data.pointMultiplier = 1.2f;
        data.primaryDamage = 20;
        data.primaryRadius = 2.5f;
        data.primaryAngle = 75;
        data.primaryDuration = 0.4f;
        data.secondaryDamage = 5;
        data.secondaryRadius = 2;
        data.secondaryAngle = 100;
        data.secondaryDuration = 0.5f;
        data.dashDistance = 6;
        data.dashDuration = 0.35f;
        data.dashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        data.dashStaminaCost = 1.2f;
        data.primaryCooldown = 0.7f;
        data.secondaryCooldown = 1.0f;
        data.blockMode = BlockMode.Counter;
        data.blockAngle = 100f;
        SaveAsset(data, "Katana");
    }

    private static void CreateSpear()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponId = 4;
        data.weaponName = "Spear";
        data.prefabName = "Spear";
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
        data.primaryCooldown = 0.6f;
        data.secondaryCooldown = 1.0f;
        SaveAsset(data, "Spear");
    }

    private static void CreateBow()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponId = 5;
        data.weaponName = "Bow";
        data.prefabName = "Bow";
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
        data.primaryCooldown = 0.5f;
        data.secondaryCooldown = 2.0f;
        SaveAsset(data, "Bow");
    }

    private static void CreatePistolShield()
    {
        var data = ScriptableObject.CreateInstance<WeaponData>();
        data.weaponId = 6;
        data.weaponName = "Pistol & Shield";
        data.prefabName = "PistolShield";
        data.weaponType = WeaponType.PistolShield;
        data.bonusHp = 18;
        data.bonusAttack = 12;
        data.bonusDefense = 10;
        data.bonusMoveSpeed = -0.5f;
        data.pointMultiplier = 1.0f;
        data.primaryDamage = 12;
        data.primaryRadius = 0.5f;
        data.primaryDuration = 0.3f;
        data.secondaryDuration = 0f;
        data.dashDistance = 3;
        data.dashDuration = 0.4f;
        data.dashCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        data.dashStaminaCost = 1f;
        data.dashCollisionRadius = 0.5f;
        data.primaryCooldown = 0.6f;
        data.secondaryCooldown = 0.3f;
        data.blockMode = BlockMode.DamageReduction;
        data.blockReductionRate = 0.5f;
        data.blockAngle = 100f;
        SaveAsset(data, "PistolShield");
    }

    private static void CreateWeaponTable()
    {
        var weaponTable = ScriptableObject.CreateInstance<WeaponTable>();
        var weaponAssets = LoadAssetsFromFolder<WeaponData>(GameConstants.FOLDER_WEAPONS_ELEMENTS, "t:WeaponData");

        SetPrivateField(weaponTable, "weapons", weaponAssets.ToArray());

        EnsureFolder(GameConstants.FOLDER_WEAPONS);
        string tablePath = $"{GameConstants.FOLDER_WEAPONS}/WeaponTable.asset";
        AssetDatabase.CreateAsset(weaponTable, tablePath);
    }

    // ===== Weapon Prefabs =====

    [MenuItem("DungeonDraft/Generate/Prefabs/Weapons/All")]
    public static void GenerateWeaponPrefabsOnly() => ExecuteGeneration("무기 프리펩", GenerateWeaponPrefabs);

    [MenuItem("DungeonDraft/Generate/Prefabs/Weapons/Greatsword")]
    public static void GenerateGreatswordPrefabOnly() => ExecuteGeneration("Greatsword 프리펩", () => GenerateWeaponPrefab("Greatsword", typeof(GreatSwordWeapon)));

    [MenuItem("DungeonDraft/Generate/Prefabs/Weapons/Sword & Shield")]
    public static void GenerateSwordShieldPrefabOnly() => ExecuteGeneration("Sword & Shield 프리펩", () => GenerateWeaponPrefab("SwordShield", typeof(SwordShieldWeapon)));

    [MenuItem("DungeonDraft/Generate/Prefabs/Weapons/Katana")]
    public static void GenerateKatanaPrefabOnly() => ExecuteGeneration("Katana 프리펩", () => GenerateWeaponPrefab("Katana", typeof(KatanaWeapon)));

    [MenuItem("DungeonDraft/Generate/Prefabs/Weapons/Spear")]
    public static void GenerateSpearPrefabOnly() => ExecuteGeneration("Spear 프리펩", () => GenerateWeaponPrefab("Spear", typeof(SpearWeapon)));

    [MenuItem("DungeonDraft/Generate/Prefabs/Weapons/Bow")]
    public static void GenerateBowPrefabOnly() => ExecuteGeneration("Bow 프리펍", () => GenerateWeaponPrefab("Bow", typeof(BowWeapon)));

    [MenuItem("DungeonDraft/Generate/Prefabs/Weapons/PistolShield")]
    public static void GeneratePistolShieldPrefabOnly() => ExecuteGeneration("PistolShield 프리펩", () => GenerateWeaponPrefab("PistolShield", typeof(PistolShieldWeapon)));

    private static void GenerateWeaponPrefabs()
    {
        EnsureFolder(GameConstants.FOLDER_WEAPONS_PREFABS);
        GenerateWeaponPrefab("Greatsword", typeof(GreatSwordWeapon));
        GenerateWeaponPrefab("SwordShield", typeof(SwordShieldWeapon));
        GenerateWeaponPrefab("Katana", typeof(KatanaWeapon));
        GenerateWeaponPrefab("Spear", typeof(SpearWeapon));
        GenerateWeaponPrefab("Bow", typeof(BowWeapon));
        GenerateWeaponPrefab("PistolShield", typeof(PistolShieldWeapon));
    }

    private static void GenerateWeaponPrefab(string weaponName, System.Type weaponType)
    {
        EnsureFolder(GameConstants.FOLDER_WEAPONS_PREFABS);
        CreateWeaponPrefab(weaponName, weaponType);
    }

    private static void CreateWeaponPrefab(string weaponName, System.Type weaponType)
    {
        var go = new GameObject(weaponName);

        // 무기 컴포넌트 추가
        var weaponComponent = (WeaponBase)go.AddComponent(weaponType);

        // 시각적 표현 (간단한 Cube)
        var meshGO = new GameObject("Mesh");
        meshGO.transform.SetParent(go.transform);
        var meshFilter = meshGO.AddComponent<MeshFilter>();
        var meshRenderer = meshGO.AddComponent<MeshRenderer>();
        meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        meshRenderer.material = new Material(Shader.Find("Standard"));

        // WeaponData 로드 및 할당
        var weaponData = Resources.Load<WeaponData>(GameConstants.GetWeaponDataPath(weaponName));
        if (weaponData != null)
        {
            var dataField = typeof(WeaponBase).GetField("data",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (dataField != null)
            {
                dataField.SetValue(weaponComponent, weaponData);
                DLog.Info($"[GameDataGenerator] {weaponName}: data 필드 할당 완료 (via reflection)");
            }
            else
            {
                DLog.Error($"[GameDataGenerator] {weaponName}: data 필드를 찾을 수 없음");
            }
        }
        else
        {
            DLog.Error($"[GameDataGenerator] {weaponName}: WeaponData를 로드할 수 없음");
        }

        // 프리펩 저장
        string prefabPath = $"{GameConstants.FOLDER_WEAPONS_PREFABS}/{weaponName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);

        DLog.Info($"[GameDataGenerator] ✓ 무기 프리펩: {weaponName}");
    }

    // ===== Skills =====

    private static void GenerateSkillData()
    {
        EnsureFolder(GameConstants.FOLDER_SKILLS_ELEMENTS);
        CreateFireballSkill();
        CreateIceBeamSkill();
        CreateHealthRegenSkill();
        CreateDamageUpSkill();
        CreateSpeedBoostSkill();
        // BowAttack 제거: 활 우클릭 차지샷은 BowWeapon.SecondaryAttack으로 처리
    }

    private static void GenerateSkillTable()
    {
        CreateSkillTable();
    }

    private static void CreateSkillTable()
    {
        var rawAssets = LoadAssetsFromFolder<SkillDataAsset>(GameConstants.FOLDER_SKILLS_ELEMENTS, "t:SkillDataAsset");

        // null asset 및 data 누락 asset 제거 후 skillId 오름차순 정렬
        var validAssets = rawAssets
            .Where(a => a != null && a.data != null)
            .OrderBy(a => a.data.skillId)
            .ToList();

        if (rawAssets.Count != validAssets.Count)
            DLog.Warning($"[GameDataGenerator] SkillTable: {rawAssets.Count - validAssets.Count}개 유효하지 않은 asset 제외됨");

        var skillTable = ScriptableObject.CreateInstance<SkillTable>();
        SetPrivateField(skillTable, "skills", validAssets);

        EnsureFolder(GameConstants.FOLDER_SKILLS);
        string tablePath = $"{GameConstants.FOLDER_SKILLS}/SkillTable.asset";

        // 기존 asset이 있으면 삭제 후 재생성 (dangling reference 및 중복 항목 제거)
        if (AssetDatabase.LoadAssetAtPath<SkillTable>(tablePath) != null)
            AssetDatabase.DeleteAsset(tablePath);

        AssetDatabase.CreateAsset(skillTable, tablePath);
        DLog.Info($"[GameDataGenerator] ✓ SkillTable 생성 완료 ({validAssets.Count}개 스킬)");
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

    // BowAttack 스킬 제거됨 (2026-05-06)
    // 이유: 활 우클릭 차지샷은 BowWeapon.SecondaryAttack/Release에서 직접 처리
    //       기획서 원칙 "무기 전용 스킬 없음" 에 따라 스킬 풀에서 제거

    private static void CreateIceBeamSkill()
    {
        var data = new SkillData
        {
            skillId = 3001,
            skillName = "Ice Beam",
            description = "냉동 빔 - 지속 범위 피해",
            category = "Active",
            activeType = "Sustain",
            executorType = "IceBeamExecutor",
            manaCost = 30,
            cooldown = 5f,
            maxTier = 5,
            tierMultipliers = new[] { 1f, 1.2f, 1.5f, 1.8f, 2.2f }
        };

        data.floatParams = new System.Collections.Generic.List<FloatParam>
        {
            new() { key = "damagePerSecond", value = 5f },
            new() { key = "tickInterval",    value = 0.3f },
            new() { key = "range",           value = 5f },
            new() { key = "width",           value = 2f },
            new() { key = "manaPerSecond",   value = 10f }
        };

        SaveSkillAsset(data, "IceBeam");
    }

    private static void CreateHealthRegenSkill()
    {
        var data = new SkillData
        {
            skillId = 4001,
            skillName = "Health Regen",
            description = "수동 - 매초 체력 재생",
            category = "Passive",
            activeType = "None",
            executorType = "PassiveExecutor",
            manaCost = 0,
            cooldown = 0,
            maxTier = 3,
            tierMultipliers = new[] { 1f, 1.5f, 2f }
        };

        data.floatParams = new System.Collections.Generic.List<FloatParam>
        {
            new() { key = "hpRegenPerSec", value = 2f }
        };

        SaveSkillAsset(data, "HealthRegen");
    }

    private static void CreateDamageUpSkill()
    {
        var data = new SkillData
        {
            skillId = 4002,
            skillName = "Damage Up",
            description = "수동 - 공격력 증가",
            category = "Passive",
            activeType = "None",
            executorType = "PassiveExecutor",
            manaCost = 0,
            cooldown = 0,
            maxTier = 3,
            tierMultipliers = new[] { 1f, 1.3f, 1.6f }
        };

        data.floatParams = new System.Collections.Generic.List<FloatParam>
        {
            new() { key = "attackBonus", value = 5f }
        };

        SaveSkillAsset(data, "DamageUp");
    }

    private static void CreateSpeedBoostSkill()
    {
        var data = new SkillData
        {
            skillId = 4003,
            skillName = "Speed Boost",
            description = "수동 - 이동속도 증가",
            category = "Passive",
            activeType = "None",
            executorType = "PassiveExecutor",
            manaCost = 0,
            cooldown = 0,
            maxTier = 3,
            tierMultipliers = new[] { 1f, 1.25f, 1.5f }
        };

        data.floatParams = new System.Collections.Generic.List<FloatParam>
        {
            new() { key = "speedBonus", value = 1f }
        };

        SaveSkillAsset(data, "SpeedBoost");
    }

    // ===== Entity Stats =====

    private static void GenerateEntityStatData()
    {
        EnsureFolder(GameConstants.FOLDER_ENTITY_STATS_ELEMENTS);
        CreatePlayerStats();
        CreateGoblinStats();
        CreateOrcStats();
        CreateTrollStats();
        CreateBossStats();
    }

    private static void GenerateEntityStatTable()
    {
        GenerateEntityStatsTable();
    }

    private static void GenerateEntityStatsTable()
    {
        var entityStatsTable = ScriptableObject.CreateInstance<EntityStatsTable>();
        var entities = LoadAssetsFromFolder<EntityStatData>(GameConstants.FOLDER_ENTITY_STATS_ELEMENTS, "t:EntityStatData");

        SetPrivateField(entityStatsTable, "entities", entities.ToArray());

        EnsureFolder(GameConstants.FOLDER_ENTITY_STATS);
        string tablePath = $"{GameConstants.FOLDER_ENTITY_STATS}/EntityStatsTable.asset";
        AssetDatabase.CreateAsset(entityStatsTable, tablePath);
    }

    // ===== Enemy Table =====

    private static void GenerateEnemyTable()
    {
        var weaponTable = Resources.Load<WeaponTable>(GameConstants.PATH_WEAPON_TABLE);
        if (weaponTable == null)
        {
            DLog.Error("[GameDataGenerator] WeaponTable을 찾을 수 없음. 먼저 무기를 생성하세요.");
            return;
        }

        // 엔티티 스탯 테이블 로드
        var entityStatsTable = Resources.Load<EntityStatsTable>(GameConstants.PATH_ENTITY_STATS_TABLE);
        if (entityStatsTable == null)
        {
            DLog.Error("[GameDataGenerator] EntityStatsTable을 찾을 수 없음. 먼저 엔티티 스탯을 생성하세요.");
            return;
        }

        var enemies = new System.Collections.Generic.List<Enemy>
        {
            CreateEnemyData(0, "Goblin", "Goblin", weaponTable, entityStatsTable, "Greatsword"),
            CreateEnemyData(1, "Orc", "Orc", weaponTable, entityStatsTable, "Spear"),
            CreateEnemyData(2, "Troll", "Troll", weaponTable, entityStatsTable, "Sword & Shield"),
            CreateEnemyData(3, "Boss", "Boss", weaponTable, entityStatsTable, "Bow")
        };

        // EnemyTable 생성
        var enemyTable = ScriptableObject.CreateInstance<EnemyTable>();
        var enemiesField = typeof(EnemyTable).GetField("enemies",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (enemiesField != null)
            enemiesField.SetValue(enemyTable, enemies.ToArray());

        // EnemyTable 저장
        EnsureFolder(GameConstants.FOLDER_ENEMIES);
        string tablePath = $"{GameConstants.FOLDER_ENEMIES}/EnemyTable.asset";
        AssetDatabase.CreateAsset(enemyTable, tablePath);
        DLog.Info($"[GameDataGenerator] EnemyTable 생성: {tablePath} ({enemies.Count}개 적)");
    }

    private static Enemy CreateEnemyData(int enemyId, string enemyName, string statName, WeaponTable weaponTable, EntityStatsTable entityStatsTable, string weaponName)
    {
        var statData = entityStatsTable.GetEntityStats(statName);
        var weaponData = weaponTable.GetWeapon(weaponName);

        if (statData == null)
        {
            DLog.Error($"[GameDataGenerator] {statName} 스탯을 찾을 수 없음");
            return null;
        }

        if (weaponData == null)
        {
            DLog.Error($"[GameDataGenerator] {weaponName} 무기를 찾을 수 없음");
            return null;
        }

        return new Enemy(enemyId, enemyName, statData, weaponData);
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

    // ===== Projectiles =====

    [MenuItem("DungeonDraft/Generate/Prefabs/Projectile Prefabs")]
    public static void GenerateProjectilePrefabsOnly() => ExecuteGeneration("발사체 프리팹", GenerateProjectilePrefabs);

    private static void GenerateProjectilePrefabs()
    {
        EnsureFolder(GameConstants.FOLDER_PROJECTILES_PREFABS);
        EnsureFolder("Assets/Art/Materials");

        // 발사체별 머터리얼 생성
        var skillMat = CreateProjectileMaterial("SkillProjectile", new Color(0f, 0.5f, 1f, 1f));
        var arrowMat = CreateProjectileMaterial("ArrowProjectile", new Color(1f, 0.8f, 0f, 1f));
        var monsterMat = CreateProjectileMaterial("MonsterProjectile", new Color(1f, 0f, 0f, 1f));
        var bossMat = CreateProjectileMaterial("BossProjectile", new Color(1f, 0.5f, 0f, 1f));

        // 발사체 프리펩 생성
        CreateProjectilePrefab("SkillProjectile", 0.5f, skillMat);
        CreateProjectilePrefab("ArrowProjectile", 0.3f, arrowMat);
        CreateProjectilePrefab("MonsterProjectile", 0.4f, monsterMat);
        CreateProjectilePrefab("BossProjectile", 0.6f, bossMat);
    }

    private static Material CreateProjectileMaterial(string materialName, Color color)
    {
        string materialPath = $"Assets/Art/Materials/Projectile_{materialName}.mat";

        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            material = new Material(ResolveProjectileShader());
            material.name = $"Projectile_{materialName}";
            AssetDatabase.CreateAsset(material, materialPath);
        }

        ConfigureProjectileMaterial(material, color);
        EditorUtility.SetDirty(material);
        DLog.Info($"[GameDataGenerator] ✓ 발사체 머터리얼: {materialName} (색상: {color})");

        return material;
    }

    private static Shader ResolveProjectileShader()
    {
        return Shader.Find("Universal Render Pipeline/Unlit")
            ?? Shader.Find("Universal Render Pipeline/Lit")
            ?? Shader.Find("Unlit/Color")
            ?? Shader.Find("Standard");
    }

    private static void ConfigureProjectileMaterial(Material material, Color color)
    {
        if (material == null)
        {
            DLog.Error("[GameDataGenerator] Projectile material is null.");
            return;
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);

        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);

        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color);
        }
    }

    private static void CreateProjectilePrefab(string projectileName, float colliderRadius, Material material)
    {
        var go = new GameObject(projectileName);

        // 발사체 스크립트 컴포넌트 추가 (타입별 지정)
        switch (projectileName)
        {
            case "SkillProjectile":
                go.AddComponent<SkillProjectile>();
                DLog.Info($"[GameDataGenerator] SkillProjectile: 스크립트 컴포넌트 추가 완료");
                break;
            case "ArrowProjectile":
                go.AddComponent<ArrowProjectile>();
                DLog.Info($"[GameDataGenerator] ArrowProjectile: 스크립트 컴포넌트 추가 완료");
                break;
            case "MonsterProjectile":
                go.AddComponent<MonsterProjectile>();
                DLog.Info($"[GameDataGenerator] MonsterProjectile: 스크립트 컴포넌트 추가 완료");
                break;
            case "BossProjectile":
                go.AddComponent<BossProjectile>();
                DLog.Info($"[GameDataGenerator] BossProjectile: 스크립트 컴포넌트 추가 완료");
                break;
            default:
                DLog.Warning($"[GameDataGenerator] ⚠️ {projectileName}: 알 수 없는 발사체 타입");
                break;
        }

        // Collider (구체)
        var collider = go.AddComponent<SphereCollider>();
        collider.radius = colliderRadius;
        collider.isTrigger = true;

        // Rigidbody (키네마틱)
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // Mesh (Sphere)
        var meshGO = new GameObject("Mesh");
        meshGO.transform.SetParent(go.transform);
        meshGO.transform.localScale = Vector3.one * (colliderRadius * 2f);

        var meshFilter = meshGO.AddComponent<MeshFilter>();
        var meshRenderer = meshGO.AddComponent<MeshRenderer>();
        meshFilter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx")
            ?? Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        meshRenderer.enabled = true;
        meshRenderer.sharedMaterial = material;

        if (meshFilter.sharedMesh == null)
            DLog.Error($"[GameDataGenerator] {projectileName}: visible mesh could not be assigned.");

        if (meshRenderer.sharedMaterial == null)
            DLog.Error($"[GameDataGenerator] {projectileName}: visible material could not be assigned.");

        // VFX (ParticleSystem)
        var vfxGO = new GameObject("VFX");
        vfxGO.transform.SetParent(go.transform);
        vfxGO.AddComponent<ParticleSystem>();
        var particleRenderer = vfxGO.GetComponent<ParticleSystemRenderer>();
        if (particleRenderer != null)
        {
            particleRenderer.sharedMaterial = material;
        }

        // 프리팹 저장
        string prefabPath = $"{GameConstants.FOLDER_PROJECTILES_PREFABS}/{projectileName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);

        DLog.Info($"[GameDataGenerator] ✓ 발사체 프리팹: {projectileName}");
    }

    // ===== Ground Effects =====

    [MenuItem("DungeonDraft/Generate/Prefabs/Ground Effect Prefabs")]
    public static void GenerateGroundEffectPrefabsOnly() => ExecuteGeneration("장판 이펙트 프리팹", GenerateGroundEffectPrefabs);

    private static void GenerateGroundEffectPrefabs()
    {
        EnsureFolder(GameConstants.FOLDER_EFFECTS_PREFABS);
        CreateGroundEffectPrefab("FireGround");
        CreateGroundEffectPrefab("PoisonGround");
        CreateGroundEffectPrefab("IceGround");
    }

    private static void CreateGroundEffectPrefab(string effectName)
    {
        var go = new GameObject(effectName);

        // 장판 이펙트 스크립트 컴포넌트 추가 (타입별 지정)
        switch (effectName)
        {
            case "FireGround":
                go.AddComponent<FireGround>();
                DLog.Info($"[GameDataGenerator] FireGround: 스크립트 컴포넌트 추가 완료");
                break;
            case "PoisonGround":
                go.AddComponent<PoisonGround>();
                DLog.Info($"[GameDataGenerator] PoisonGround: 스크립트 컴포넌트 추가 완료");
                break;
            case "IceGround":
                go.AddComponent<IceGround>();
                DLog.Info($"[GameDataGenerator] IceGround: 스크립트 컴포넌트 추가 완료");
                break;
            default:
                DLog.Warning($"[GameDataGenerator] ⚠️ {effectName}: 알 수 없는 이펙트 타입");
                break;
        }

        // Collider (Trigger)
        var collider = go.AddComponent<SphereCollider>();
        collider.radius = 3f;
        collider.isTrigger = true;

        // VFX (ParticleSystem)
        var vfxGO = new GameObject("VFX");
        vfxGO.transform.SetParent(go.transform);
        vfxGO.AddComponent<ParticleSystem>();

        // 프리팹 저장
        string prefabPath = $"{GameConstants.FOLDER_EFFECTS_PREFABS}/{effectName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);

        DLog.Info($"[GameDataGenerator] ✓ 장판 프리팹: {effectName}");
    }

    // ===== Utility =====

    private static void ExecuteGeneration(string name, System.Action generateAction)
    {
        DLog.Info($"[GameDataGenerator] {name} 생성 중...");
        generateAction?.Invoke();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        DLog.Info($"[GameDataGenerator] ✅ {name} 생성 완료!");
    }

    private static void SetPrivateField<T>(object obj, string fieldName, T value)
    {
        var field = obj.GetType().GetField(fieldName, PrivateFlags);
        if (field != null)
            field.SetValue(obj, value);
    }

    private static System.Collections.Generic.List<T> LoadAssetsFromFolder<T>(string folderPath, string searchFilter)
        where T : UnityEngine.Object
    {
        var assets = new System.Collections.Generic.List<T>();
        string[] guids = AssetDatabase.FindAssets(searchFilter, new[] { folderPath });
        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                assets.Add(asset);
        }
        return assets;
    }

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
        EnsureFolder(GameConstants.FOLDER_WEAPONS_ELEMENTS);
        string path = $"{GameConstants.FOLDER_WEAPONS_ELEMENTS}/{name}.asset";
        AssetDatabase.CreateAsset(data, path);
    }

    private static void SaveSkillAsset(SkillData data, string name)
    {
        var asset = ScriptableObject.CreateInstance<SkillDataAsset>();
        asset.data = data;
        EnsureFolder(GameConstants.FOLDER_SKILLS_ELEMENTS);
        string path = $"{GameConstants.FOLDER_SKILLS_ELEMENTS}/{name}.asset";
        if (AssetDatabase.LoadAssetAtPath<SkillDataAsset>(path) != null)
            AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(asset, path);
    }

    private static void SaveEntityStat(EntityStatData data, string name)
    {
        EnsureFolder(GameConstants.FOLDER_ENTITY_STATS_ELEMENTS);
        string path = $"{GameConstants.FOLDER_ENTITY_STATS_ELEMENTS}/{name}.asset";
        AssetDatabase.CreateAsset(data, path);
    }

    // ===== Stages =====

    private static void GenerateStageTable()
    {
        CreateStageTable();
    }

    private static void CreateStageTable()
    {
        var stageTable = ScriptableObject.CreateInstance<StageTable>();

        var stages = new System.Collections.Generic.List<StageData>
        {
            // 라운드 0: 고블린 3마리 (1.0배)
            new StageData(
                0,
                "Round 1 - Goblin",
                new EnemySpawn[]
                {
                    new(0, 1.0f),
                    new(0, 1.0f),
                    new(0, 1.0f),
                },
                StageType.Normal
            ),

            // 라운드 1: 고블린 2마리 + 오크 1마리 (난이도 증가)
            new StageData(
                1,
                "Round 2 - Goblin & Orc",
                new EnemySpawn[]
                {
                    new(0, 1.1f),
                    new(1, 1.2f),
                    new(0, 1.1f),
                },
                StageType.Normal
            ),

            // 라운드 2: 오크 2마리 + 트롤 1마리
            new StageData(
                2,
                "Round 3 - Orc & Troll",
                new EnemySpawn[]
                {
                    new(1, 1.2f),
                    new(2, 1.3f),
                    new(1, 1.2f),
                },
                StageType.Normal
            ),

            // 라운드 3: 보스 스테이지
            new StageData(
                3,
                "Boss - Troll Boss",
                new EnemySpawn[]
                {
                    new(3, 2.0f),
                },
                StageType.Boss
            ),

            // 라운드 4: 엘리트 라운드
            new StageData(
                4,
                "Round 5 - Elite",
                new EnemySpawn[]
                {
                    new(2, 1.4f),
                    new(2, 1.4f),
                    new(2, 1.5f),
                },
                StageType.Elite
            ),

            // 라운드 5: 보스 2 (더 강한 보스)
            new StageData(
                5,
                "Boss 2 - Final Boss",
                new EnemySpawn[]
                {
                    new(3, 2.5f),
                },
                StageType.Boss
            ),
        };

        SetPrivateField(stageTable, "stages", stages.ToArray());

        EnsureFolder("Assets/Resources/GameData/Stages");
        string tablePath = "Assets/Resources/GameData/Stages/StageTable.asset";
        AssetDatabase.CreateAsset(stageTable, tablePath);

        DLog.Info("[GameDataGenerator] ✓ StageTable 생성 완료");
    }

}
