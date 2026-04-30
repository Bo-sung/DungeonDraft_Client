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
    private static string WeaponFolderPath => GameConstants.FOLDER_WEAPONS;
    private static string SkillFolderPath => GameConstants.FOLDER_SKILLS;
    private static string ProjectileFolderPath => GameConstants.FOLDER_PROJECTILES;
    private static string EffectFolderPath => GameConstants.FOLDER_EFFECTS;
    private static string EntityStatFolderPath => GameConstants.FOLDER_ENTITY_STATS;

    [MenuItem("DungeonDraft/Generate/Initialize All Game Data")]
    public static void GenerateAllData()
    {
        Debug.Log("[GameDataGenerator] 게임 데이터 생성 시작...");

        GenerateWeapons();
        GenerateWeaponPrefabs();
        GenerateSkills();
        GenerateEntityStats();
        GenerateProjectilePrefabs();
        GenerateGroundEffectPrefabs();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[GameDataGenerator] ✅ 모든 게임 데이터 생성 완료!");
    }

    [MenuItem("DungeonDraft/Generate/Entity Stats Table")]
    public static void GenerateEntityStatsTableOnly()
    {
        Debug.Log("[GameDataGenerator] EntityStatsTable 생성 중...");
        GenerateEntityStatsTable();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[GameDataGenerator] ✅ EntityStatsTable 생성 완료!");
    }

    [MenuItem("DungeonDraft/Generate/Weapon Table")]
    public static void GenerateWeaponTableOnly()
    {
        Debug.Log("[GameDataGenerator] WeaponTable 생성 중...");
        CreateWeaponTable();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[GameDataGenerator] ✅ WeaponTable 생성 완료!");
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

        // WeaponTable 생성
        CreateWeaponTable();

        Debug.Log("[GameDataGenerator] ✓ 무기 데이터 4개 + WeaponTable 생성 완료");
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

    private static void CreateWeaponTable()
    {
        var weaponTable = ScriptableObject.CreateInstance<WeaponTable>();
        var weaponAssets = new System.Collections.Generic.List<WeaponData>();

        // 폴더에서 생성된 WeaponData 로드
        string[] weaponGuids = AssetDatabase.FindAssets("t:WeaponData", new[] { WeaponFolderPath });
        foreach (var guid in weaponGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<WeaponData>(path);
            if (asset != null)
                weaponAssets.Add(asset);
        }

        // WeaponTable에 무기 할당
        var weaponsField = typeof(WeaponTable).GetField("weapons",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (weaponsField != null)
            weaponsField.SetValue(weaponTable, weaponAssets.ToArray());

        // WeaponTable 저장 (Resources/Data 폴더)
        EnsureFolder("Assets/Resources/Data");
        string tablePath = "Assets/Resources/Data/WeaponTable.asset";
        AssetDatabase.CreateAsset(weaponTable, tablePath);
        Debug.Log($"[GameDataGenerator] WeaponTable 생성: {tablePath} ({weaponAssets.Count}개 무기)");
    }

    // ===== Weapon Prefabs =====

    private static void GenerateWeaponPrefabs()
    {
        Debug.Log("[GameDataGenerator] 무기 프리펩 생성 중...");
        EnsureFolder("Assets/Resources/Weapons");

        CreateWeaponPrefab("Greatsword", typeof(GreatSwordWeapon));
        CreateWeaponPrefab("SwordShield", typeof(SwordShieldWeapon));
        CreateWeaponPrefab("Spear", typeof(SpearWeapon));
        CreateWeaponPrefab("Bow", typeof(BowWeapon));

        Debug.Log("[GameDataGenerator] ✓ 무기 프리펩 4개 생성 완료");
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
        var weaponData = Resources.Load<WeaponData>(GameConstants.GetWeaponPath(weaponName));
        if (weaponData != null)
        {
            var dataField = typeof(WeaponBase).GetField("data",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (dataField != null)
                dataField.SetValue(weaponComponent, weaponData);
        }

        // 프리펩 저장
        string prefabPath = $"Assets/Resources/Weapons/{weaponName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);

        Debug.Log($"[GameDataGenerator] ✓ 무기 프리펩: {weaponName}");
    }

    // ===== Skills =====

    private static void GenerateSkills()
    {
        Debug.Log("[GameDataGenerator] 스킬 데이터 생성 중...");
        EnsureFolder(SkillFolderPath);

        CreateFireballSkill();
        CreateBowAttackSkill();
        CreateIceBeamSkill();

        // SkillTable 생성
        CreateSkillTable();

        Debug.Log("[GameDataGenerator] ✓ 스킬 데이터 3개 + SkillTable 생성 완료");
    }

    private static void CreateSkillTable()
    {
        var skillTable = ScriptableObject.CreateInstance<SkillTable>();
        var skillAssets = new System.Collections.Generic.List<SkillDataAsset>();

        // 폴더에서 생성된 SkillDataAsset 로드
        string[] skillGuids = AssetDatabase.FindAssets("t:SkillDataAsset", new[] { SkillFolderPath });
        foreach (var guid in skillGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<SkillDataAsset>(path);
            if (asset != null)
                skillAssets.Add(asset);
        }

        // SkillTable에 스킬 할당
        var skillsField = typeof(SkillTable).GetField("skills",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (skillsField != null)
            skillsField.SetValue(skillTable, skillAssets);

        // SkillTable 저장
        string tablePath = $"{SkillFolderPath}/SkillTable.asset";
        AssetDatabase.CreateAsset(skillTable, tablePath);
        Debug.Log($"[GameDataGenerator] SkillTable 생성: {tablePath} ({skillAssets.Count}개 스킬)");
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

        // EntityStatsTable 생성
        GenerateEntityStatsTable();
    }

    private static void GenerateEntityStatsTable()
    {
        Debug.Log("[GameDataGenerator] EntityStatsTable 생성 중...");

        var entityStatsTable = ScriptableObject.CreateInstance<EntityStatsTable>();
        var entities = new System.Collections.Generic.List<EntityStatData>();

        // Elements 폴더에서 모든 EntityStatData 로드
        string elementsFolderPath = "Assets/Resources/GameData/EntityStats/Elements";
        string[] statGuids = AssetDatabase.FindAssets("t:EntityStatData", new[] { elementsFolderPath });
        foreach (var guid in statGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<EntityStatData>(path);
            if (asset != null)
                entities.Add(asset);
        }

        // EntityStatsTable에 엔티티 할당
        var entitiesField = typeof(EntityStatsTable).GetField("entities",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (entitiesField != null)
            entitiesField.SetValue(entityStatsTable, entities.ToArray());

        // EntityStatsTable 저장
        EnsureFolder("Assets/Resources/GameData/EntityStats");
        string tablePath = "Assets/Resources/GameData/EntityStats/EntityStatsTable.asset";
        AssetDatabase.CreateAsset(entityStatsTable, tablePath);
        Debug.Log($"[GameDataGenerator] EntityStatsTable 생성: {tablePath} ({entities.Count}개 엔티티)");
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

    private static void GenerateProjectilePrefabs()
    {
        Debug.Log("[GameDataGenerator] 발사체 프리팹 생성 중...");
        EnsureFolder(ProjectileFolderPath);

        CreateSkillProjectilePrefab();
        CreateArrowProjectilePrefab();
        CreateMonsterProjectilePrefab();
        CreateBossProjectilePrefab();

        Debug.Log("[GameDataGenerator] ✓ 발사체 프리팹 4개 생성 완료");
    }

    private static void CreateSkillProjectilePrefab()
    {
        var go = new GameObject("SkillProjectile");
        go.AddComponent<SphereCollider>().radius = 0.5f;
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // Mesh (Sphere)
        var mesh = new GameObject("Mesh");
        mesh.transform.SetParent(go.transform);
        mesh.transform.localPosition = Vector3.zero;
        mesh.transform.localScale = Vector3.one * 1.0f;
        var meshFilter = mesh.AddComponent<MeshFilter>();
        var meshRenderer = mesh.AddComponent<MeshRenderer>();
        meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        meshRenderer.material = new Material(Shader.Find("Standard"));

        // VFX
        var vfx = new GameObject("VFX");
        vfx.transform.SetParent(go.transform);
        vfx.transform.localPosition = Vector3.zero;
        vfx.AddComponent<ParticleSystem>();

        SavePrefab(go, "SkillProjectile");
    }

    private static void CreateArrowProjectilePrefab()
    {
        var go = new GameObject("ArrowProjectile");
        go.AddComponent<SphereCollider>().radius = 0.3f;
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // Mesh (Sphere)
        var mesh = new GameObject("Mesh");
        mesh.transform.SetParent(go.transform);
        mesh.transform.localPosition = Vector3.zero;
        mesh.transform.localScale = Vector3.one * 0.6f;
        var meshFilter = mesh.AddComponent<MeshFilter>();
        var meshRenderer = mesh.AddComponent<MeshRenderer>();
        meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        meshRenderer.material = new Material(Shader.Find("Standard"));

        // VFX
        var vfx = new GameObject("VFX");
        vfx.transform.SetParent(go.transform);
        vfx.transform.localPosition = Vector3.zero;
        vfx.AddComponent<ParticleSystem>();

        SavePrefab(go, "ArrowProjectile");
    }

    private static void CreateMonsterProjectilePrefab()
    {
        var go = new GameObject("MonsterProjectile");
        go.AddComponent<SphereCollider>().radius = 0.4f;
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // Mesh (Sphere)
        var mesh = new GameObject("Mesh");
        mesh.transform.SetParent(go.transform);
        mesh.transform.localPosition = Vector3.zero;
        mesh.transform.localScale = Vector3.one * 0.8f;
        var meshFilter = mesh.AddComponent<MeshFilter>();
        var meshRenderer = mesh.AddComponent<MeshRenderer>();
        meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        meshRenderer.material = new Material(Shader.Find("Standard"));

        // VFX
        var vfx = new GameObject("VFX");
        vfx.transform.SetParent(go.transform);
        vfx.transform.localPosition = Vector3.zero;
        vfx.AddComponent<ParticleSystem>();

        SavePrefab(go, "MonsterProjectile");
    }

    private static void CreateBossProjectilePrefab()
    {
        var go = new GameObject("BossProjectile");
        go.AddComponent<SphereCollider>().radius = 0.6f;
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // Mesh (Sphere)
        var mesh = new GameObject("Mesh");
        mesh.transform.SetParent(go.transform);
        mesh.transform.localPosition = Vector3.zero;
        mesh.transform.localScale = Vector3.one * 1.2f;
        var meshFilter = mesh.AddComponent<MeshFilter>();
        var meshRenderer = mesh.AddComponent<MeshRenderer>();
        meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        meshRenderer.material = new Material(Shader.Find("Standard"));

        // VFX
        var vfx = new GameObject("VFX");
        vfx.transform.SetParent(go.transform);
        vfx.transform.localPosition = Vector3.zero;
        vfx.AddComponent<ParticleSystem>();

        SavePrefab(go, "BossProjectile");
    }

    // ===== Ground Effects =====

    private static void GenerateGroundEffectPrefabs()
    {
        Debug.Log("[GameDataGenerator] 장판 이펙트 프리팹 생성 중...");
        EnsureFolder(EffectFolderPath);

        CreateFireGroundPrefab();
        CreatePoisonGroundPrefab();
        CreateIceGroundPrefab();

        Debug.Log("[GameDataGenerator] ✓ 장판 이펙트 프리팹 3개 생성 완료");
    }

    private static void CreateFireGroundPrefab()
    {
        var go = new GameObject("FireGround");
        var col = go.AddComponent<SphereCollider>();
        col.radius = 3f;
        col.isTrigger = true;

        // VFX
        var vfx = new GameObject("VFX");
        vfx.transform.SetParent(go.transform);
        vfx.transform.localPosition = Vector3.zero;
        vfx.AddComponent<ParticleSystem>();

        SavePrefab(go, "FireGround", EffectFolderPath);
    }

    private static void CreatePoisonGroundPrefab()
    {
        var go = new GameObject("PoisonGround");
        var col = go.AddComponent<SphereCollider>();
        col.radius = 3f;
        col.isTrigger = true;

        // VFX
        var vfx = new GameObject("VFX");
        vfx.transform.SetParent(go.transform);
        vfx.transform.localPosition = Vector3.zero;
        vfx.AddComponent<ParticleSystem>();

        SavePrefab(go, "PoisonGround", EffectFolderPath);
    }

    private static void CreateIceGroundPrefab()
    {
        var go = new GameObject("IceGround");
        var col = go.AddComponent<SphereCollider>();
        col.radius = 3f;
        col.isTrigger = true;

        // VFX
        var vfx = new GameObject("VFX");
        vfx.transform.SetParent(go.transform);
        vfx.transform.localPosition = Vector3.zero;
        vfx.AddComponent<ParticleSystem>();

        SavePrefab(go, "IceGround", EffectFolderPath);
    }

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

    private static void SavePrefab(GameObject go, string name, string folderPath = null)
    {
        if (folderPath == null)
            folderPath = ProjectileFolderPath;

        string path = $"{folderPath}/{name}.prefab";
        Debug.Log($"[SavePrefab] 저장 경로: {path}");

        bool success = PrefabUtility.SaveAsPrefabAsset(go, path);
        if (!success)
            Debug.LogError($"[SavePrefab] 프리펩 저장 실패: {path}");

        Object.DestroyImmediate(go);
    }
}
