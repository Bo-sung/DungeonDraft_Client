using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// 테스트 씬 자동 구성 (Editor 스크립트)
///
/// 역할:
/// - GameManager, RoomManager, RewardSystem 자동 배치
/// - Player GameObject 생성 (PlayerEntity, Rigidbody, Collider)
/// - Minion Prefab 생성 (MinionEntity, AIController)
/// - 스폰 포인트 배치
///
/// 사용:
/// 1. DungeonDraft > Setup > Create Test Game Scene 클릭
/// 2. SampleScene에 모든 GameObjects 자동 배치
/// 3. Inspector에서 무기/스킬 선택 가능
/// </summary>
public class TestSceneSetup
{
    [MenuItem("DungeonDraft/Setup/Create Test Game Scene")]
    public static void CreateTestScene()
    {
        Debug.Log("[TestSceneSetup] 테스트 씬 구성 시작...");

        // 현재 씬 참조
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.name != "SampleScene")
        {
            Debug.LogWarning("[TestSceneSetup] SampleScene이 아님. SampleScene을 로드하세요.");
            return;
        }

        // 기존 오브젝트 정리
        ClearExistingSetup();

        // 1. GameManager 생성 (AttackRangeRenderer 컴포넌트 포함)
        var gameManagerGO = CreateGameManager();

        // 2. Player 생성
        var playerGO = CreatePlayer();

        // 3. Minion Prefab 생성
        CreateMinionPrefab();

        // 4. 스폰 포인트 배치
        CreateSpawnPoints();

        // 5. 씬 저장
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log("[TestSceneSetup] ✅ 테스트 씬 구성 완료!");
        Debug.Log("[TestSceneSetup] Player와 GameManager 참조를 Inspector에서 확인하세요");
    }

    [MenuItem("DungeonDraft/Setup/Full Automation (Data + Scene + Play)")]
    public static void FullAutomation()
    {
        Debug.Log("[TestSceneSetup] 전체 자동화 시작...");

        // 1. 게임 데이터 생성
        GameDataGenerator.GenerateAllData();

        // 2. 씬 구성
        CreateTestScene();

        // 3. 플레이 모드 시작
        EditorApplication.isPlaying = true;
        Debug.Log("[TestSceneSetup] 플레이 모드 시작됨");
    }

    private static void SetupWeaponStructure(GameObject weaponGO)
    {
        if (weaponGO == null) return;

        var swordShieldWeapon = weaponGO.GetComponent<SwordShieldWeapon>();
        if (swordShieldWeapon == null) return;

        // Create Mesh child
        var meshGO = weaponGO.transform.Find("Mesh")?.gameObject;
        if (meshGO == null)
        {
            meshGO = new GameObject("Mesh");
            meshGO.transform.SetParent(weaponGO.transform);
            meshGO.transform.localPosition = Vector3.zero;
            meshGO.transform.localRotation = Quaternion.identity;

            var meshMF = meshGO.AddComponent<MeshFilter>();
            var meshMR = meshGO.AddComponent<MeshRenderer>();
            meshMF.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            meshMR.material = new Material(Shader.Find("Standard"));
        }

        // Create Sword bone (transform pivot only, not rendered)
        var swordBone = meshGO.transform.Find("Sword")?.gameObject;
        if (swordBone == null)
        {
            swordBone = new GameObject("Sword");
            swordBone.transform.SetParent(meshGO.transform);
            swordBone.transform.localPosition = new Vector3(0.3f, 0, 0);
            swordBone.transform.localRotation = Quaternion.identity;
        }

        // Create Shield bone (transform pivot only, not rendered)
        var shieldBone = meshGO.transform.Find("Shield")?.gameObject;
        if (shieldBone == null)
        {
            shieldBone = new GameObject("Shield");
            shieldBone.transform.SetParent(meshGO.transform);
            shieldBone.transform.localPosition = new Vector3(-0.3f, 0, 0);
            shieldBone.transform.localRotation = Quaternion.identity;
        }

        // Add Animator component
        var unityAnimator = weaponGO.GetComponent<Animator>();
        if (unityAnimator == null)
        {
            unityAnimator = weaponGO.AddComponent<Animator>();
        }

        // Load and assign Animator Controller
        var controller = Resources.Load<RuntimeAnimatorController>("Art/Animations/Weapons/SwordShield/SwordShieldWeapon");
        if (controller != null)
        {
            unityAnimator.runtimeAnimatorController = controller;
            unityAnimator.applyRootMotion = false;
            Debug.Log("[TestSceneSetup] Animator Controller 할당됨");
        }
        else
        {
            Debug.LogWarning("[TestSceneSetup] SwordShieldWeapon Controller를 찾을 수 없음 (Resources/Art/Animations/Weapons/SwordShield/SwordShieldWeapon.controller 필요)");
        }

        // Add SwordShieldAnimator if not present
        var swordShieldAnimator = weaponGO.GetComponent<SwordShieldAnimator>();
        if (swordShieldAnimator == null)
        {
            swordShieldAnimator = weaponGO.AddComponent<SwordShieldAnimator>();
        }

        swordShieldAnimator.swordBone = swordBone.transform;
        swordShieldAnimator.shieldBone = shieldBone.transform;
        swordShieldAnimator.CacheIdleRotations();

        Debug.Log("[TestSceneSetup] ✓ 무기 구조 설정됨");
    }

    private static void ClearExistingSetup()
    {
        var existingGM = Object.FindFirstObjectByType<GameManager>();
        if (existingGM != null)
            Object.DestroyImmediate(existingGM.gameObject);  // AttackRangeRenderer도 함께 정리됨

        var existingPlayer = Object.FindFirstObjectByType<PlayerEntity>();
        if (existingPlayer != null && existingPlayer.name == "Player")
            Object.DestroyImmediate(existingPlayer.gameObject);

        var existingMinions = Object.FindObjectsByType<MinionEntity>(FindObjectsSortMode.None);
        foreach (var minion in existingMinions)
            Object.DestroyImmediate(minion.gameObject);
    }

    private static GameObject CreateGameManager()
    {
        var go = new GameObject("GameManager");

        // 태그가 존재하면 설정
        try { go.tag = "GameManager"; }
        catch { /* 태그 없으면 무시 */ }

        var gm = go.AddComponent<GameManager>();
        var rewardSys = go.AddComponent<RewardSystem>();
        var roomMgr = go.AddComponent<RoomManager>();

        Debug.Log("[TestSceneSetup] ✓ GameManager 생성됨");
        return go;
    }

    private static GameObject CreatePlayer()
    {
        var go = new GameObject("Player");
        go.tag = GameConstants.TAG_PLAYER;
        go.layer = GameConstants.LAYER_TEAM1_INT;
        go.transform.position = Vector3.zero;

        // 1. 물리 컴포넌트 먼저 추가
        var rb = go.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.mass = 1f;

        var collider = go.AddComponent<CapsuleCollider>();
        collider.height = 1.8f;
        collider.radius = 0.4f;

        // Mesh 추가 (Capsule)
        var meshGO = new GameObject("Mesh");
        meshGO.transform.SetParent(go.transform);
        meshGO.transform.localPosition = Vector3.zero;
        meshGO.transform.localScale = new Vector3(0.8f, 1.8f, 0.8f);
        var meshFilter = meshGO.AddComponent<MeshFilter>();
        var meshRenderer = meshGO.AddComponent<MeshRenderer>();
        meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Capsule.fbx");
        meshRenderer.material = new Material(Shader.Find("Standard"));

        // Mesh에 CharacterAnimator 추가
        meshGO.AddComponent<CharacterAnimator>();

        // 2. 컨트롤러 추가
        var playerController = go.AddComponent<PlayerController>();

        // 3. 엔티티 + 애니메이션 컴포넌트 추가
        var playerEntity = go.AddComponent<PlayerEntity>();
        go.AddComponent<SkillComponent>();
        go.AddComponent<WeaponAnimator>();

        // 4. StatData 할당
        var playerStatData = Resources.Load<EntityStatData>(GameConstants.PATH_STAT_PLAYER);
        if (playerStatData != null)
        {
            playerEntity.SetStatData(playerStatData);
            Debug.Log("[TestSceneSetup] Player StatData 할당됨");
        }
        else
        {
            Debug.LogError("[TestSceneSetup] Player EntityStatData 없음 - GameDataGenerator 실행 필요");
        }

        // 5. WeaponSlot 생성 및 무기 프리펩 할당
        var weaponSlot = new GameObject("WeaponSlot");
        weaponSlot.transform.SetParent(go.transform);
        weaponSlot.transform.localPosition = Vector3.zero;

        var weaponPrefab = Resources.Load<GameObject>(GameConstants.PATH_WEAPON_SWORD_SHIELD);
        if (weaponPrefab != null)
        {
            var weaponGO = PrefabUtility.InstantiatePrefab(weaponPrefab, weaponSlot.transform) as GameObject;
            var weapon = weaponGO.GetComponent<WeaponBase>();
            if (weapon != null)
            {
                SetupWeaponStructure(weaponGO);
                playerEntity.EquipWeapon(weapon);
                Debug.Log("[TestSceneSetup] Player 무기 할당됨 (Sword & Shield)");
            }
        }
        else
        {
            Debug.LogWarning("[TestSceneSetup] SwordShield 프리펩 없음");
        }

        Debug.Log("[TestSceneSetup] ✓ Player 생성됨");
        return go;
    }

    private static void CreateMinionPrefab()
    {
        string prefabPath = GameConstants.FOLDER_CHARACTERS;
        if (!System.IO.Directory.Exists(prefabPath))
            System.IO.Directory.CreateDirectory(prefabPath);

        string minionPrefabPath = prefabPath + "/Minion.prefab";

        var minionGO = new GameObject("Minion");
        minionGO.tag = GameConstants.TAG_ENEMY;
        minionGO.layer = GameConstants.LAYER_TEAM2_INT;

        // 1. 물리 컴포넌트 먼저 추가
        var rb = minionGO.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.mass = 0.8f;

        var collider = minionGO.AddComponent<CapsuleCollider>();
        collider.height = 1.6f;
        collider.radius = 0.35f;

        // Mesh 추가 (Capsule)
        var minionMeshGO = new GameObject("Mesh");
        minionMeshGO.transform.SetParent(minionGO.transform);
        minionMeshGO.transform.localPosition = Vector3.zero;
        minionMeshGO.transform.localScale = new Vector3(0.7f, 1.6f, 0.7f);
        var minionMeshFilter = minionMeshGO.AddComponent<MeshFilter>();
        var minionMeshRenderer = minionMeshGO.AddComponent<MeshRenderer>();
        minionMeshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Capsule.fbx");
        minionMeshRenderer.material = new Material(Shader.Find("Standard"));

        // Mesh에 CharacterAnimator 추가
        minionMeshGO.AddComponent<CharacterAnimator>();

        // 2. 컨트롤러 추가
        var aiController = minionGO.AddComponent<AIController>();

        // 3. 엔티티 + 애니메이션 컴포넌트 추가
        var minionEntity = minionGO.AddComponent<MinionEntity>();
        minionGO.AddComponent<SkillComponent>();
        minionGO.AddComponent<WeaponAnimator>();

        // 4. StatData 할당 (Goblin)
        var minionStatData = Resources.Load<EntityStatData>(GameConstants.PATH_STAT_GOBLIN);
        if (minionStatData != null)
        {
            minionEntity.SetStatData(minionStatData);
            Debug.Log("[TestSceneSetup] Minion StatData 할당됨");
        }
        else
        {
            Debug.LogError("[TestSceneSetup] Goblin EntityStatData 없음 - GameDataGenerator 실행 필요");
        }

        // 5. WeaponSlot 생성 및 무기 프리펩 할당
        var minionWeaponSlot = new GameObject("WeaponSlot");
        minionWeaponSlot.transform.SetParent(minionGO.transform);
        minionWeaponSlot.transform.localPosition = Vector3.zero;

        var minionWeaponPrefab = Resources.Load<GameObject>(GameConstants.PATH_WEAPON_SWORD_SHIELD);
        if (minionWeaponPrefab != null)
        {
            var weaponGO = PrefabUtility.InstantiatePrefab(minionWeaponPrefab, minionWeaponSlot.transform) as GameObject;
            var weapon = weaponGO.GetComponent<WeaponBase>();
            if (weapon != null)
            {
                SetupWeaponStructure(weaponGO);
                minionEntity.EquipWeapon(weapon);
                Debug.Log("[TestSceneSetup] Minion 무기 할당됨 (Sword & Shield)");
            }
        }
        else
        {
            Debug.LogWarning("[TestSceneSetup] SwordShield 프리펩 없음");
        }

        var prefab = PrefabUtility.SaveAsPrefabAsset(minionGO, minionPrefabPath);
        Object.DestroyImmediate(minionGO);

        Debug.Log($"[TestSceneSetup] ✓ Minion Prefab 생성됨");
    }

    private static void CreateSpawnPoints()
    {
        var spawnParent = new GameObject("SpawnPoints");
        var playerTransform = Object.FindFirstObjectByType<PlayerEntity>().transform;
        var minionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Minion.prefab");

        int spawnCount = 3;
        float radius = 8f;

        for (int i = 0; i < spawnCount; i++)
        {
            float angle = (i / (float)spawnCount) * 360f * Mathf.Deg2Rad;
            Vector3 spawnPos = new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius
            );

            // Minion 인스턴스 생성
            GameObject minionGO;
            if (minionPrefab != null)
            {
                minionGO = PrefabUtility.InstantiatePrefab(minionPrefab) as GameObject;
                minionGO.transform.position = spawnPos;

                // 프리팹 Mesh에 CharacterAnimator 추가
                var meshGO = minionGO.transform.Find("Mesh")?.gameObject;
                if (meshGO != null && meshGO.GetComponent<CharacterAnimator>() == null)
                    meshGO.AddComponent<CharacterAnimator>();
            }
            else
            {
                // Prefab 없으면 동적 생성
                minionGO = new GameObject($"Minion_{i}");
                minionGO.tag = GameConstants.TAG_ENEMY;
                minionGO.layer = GameConstants.LAYER_TEAM2_INT;
                minionGO.transform.position = spawnPos;

                // 1. 물리 컴포넌트 먼저
                var rb = minionGO.AddComponent<Rigidbody>();
                rb.constraints = RigidbodyConstraints.FreezeRotation;
                minionGO.AddComponent<CapsuleCollider>();

                // Mesh 추가 (Capsule)
                var spawnMeshGO = new GameObject("Mesh");
                spawnMeshGO.transform.SetParent(minionGO.transform);
                spawnMeshGO.transform.localPosition = Vector3.zero;
                spawnMeshGO.transform.localScale = new Vector3(0.7f, 1.6f, 0.7f);
                var spawnMeshFilter = spawnMeshGO.AddComponent<MeshFilter>();
                var spawnMeshRenderer = spawnMeshGO.AddComponent<MeshRenderer>();
                spawnMeshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Capsule.fbx");
                spawnMeshRenderer.material = new Material(Shader.Find("Standard"));

                // Mesh에 CharacterAnimator 추가
                spawnMeshGO.AddComponent<CharacterAnimator>();

                // 2. 컨트롤러 추가
                minionGO.AddComponent<AIController>();

                // 3. 엔티티 + 애니메이션 추가
                minionGO.AddComponent<MinionEntity>();
                minionGO.AddComponent<SkillComponent>();
                minionGO.AddComponent<WeaponAnimator>();
            }

            minionGO.transform.SetParent(spawnParent.transform);
            minionGO.name = $"Minion_{i}";

            // StatData 할당
            var minionEntity = minionGO.GetComponent<MinionEntity>();
            if (minionEntity != null)
            {
                // StatData 할당
                var minionStatData = Resources.Load<EntityStatData>(GameConstants.PATH_STAT_GOBLIN);
                if (minionStatData != null)
                    minionEntity.SetStatData(minionStatData);

                // 무기 할당
                var weaponSlotGO = new GameObject("WeaponSlot");
                weaponSlotGO.transform.SetParent(minionGO.transform);
                weaponSlotGO.transform.localPosition = Vector3.zero;

                var spawnWeaponPrefab = Resources.Load<GameObject>(GameConstants.PATH_WEAPON_SWORD_SHIELD);
                if (spawnWeaponPrefab != null)
                {
                    var weaponGO = PrefabUtility.InstantiatePrefab(spawnWeaponPrefab, weaponSlotGO.transform) as GameObject;
                    var weapon = weaponGO.GetComponent<WeaponBase>();
                    if (weapon != null)
                    {
                        SetupWeaponStructure(weaponGO);
                        minionEntity.EquipWeapon(weapon);
                    }
                }
            }

            Debug.Log($"[TestSceneSetup] ✓ Minion 생성: {minionGO.name} at {spawnPos}");
        }

        Debug.Log("[TestSceneSetup] ✓ 미니언 3개 배치됨");
    }

}
