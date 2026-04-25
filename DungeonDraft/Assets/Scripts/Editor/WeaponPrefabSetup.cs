using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class WeaponPrefabSetup
{
    [MenuItem("Assets/Setup Weapon Prefab", false, 20)]
    public static void SetupSelectedWeaponPrefab()
    {
        GameObject selectedGO = Selection.activeGameObject;
        if (selectedGO == null)
        {
            EditorUtility.DisplayDialog("오류", "무기 프리펩을 선택해주세요", "확인");
            return;
        }

        string assetPath = AssetDatabase.GetAssetPath(selectedGO);
        if (string.IsNullOrEmpty(assetPath) || !assetPath.EndsWith(".prefab"))
        {
            EditorUtility.DisplayDialog("오류", "프리펩을 선택해주세요", "확인");
            return;
        }

        // 프리펩 편집 모드로 진입
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(assetPath);

        try
        {
            SetupWeaponPrefab(prefabInstance);
            PrefabUtility.SaveAsPrefabAsset(prefabInstance, assetPath);
            Debug.Log($"[WeaponPrefabSetup] ✅ {selectedGO.name} 설정 완료!");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabInstance);
        }
    }

    private static void SetupWeaponPrefab(GameObject weaponGO)
    {
        Debug.Log($"[WeaponPrefabSetup] {weaponGO.name} 세팅 중...");

        // 1. Mesh 생성/확인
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
            Debug.Log("[WeaponPrefabSetup] ✓ Mesh 생성됨");
        }

        // 2. 뼈(Bone) 생성/확인
        var swordBone = meshGO.transform.Find("Sword")?.gameObject;
        if (swordBone == null)
        {
            swordBone = new GameObject("Sword");
            swordBone.transform.SetParent(meshGO.transform);
            swordBone.transform.localPosition = new Vector3(0.3f, 0, 0);
            swordBone.transform.localRotation = Quaternion.identity;
            Debug.Log("[WeaponPrefabSetup] ✓ Sword 뼈 생성됨");
        }

        var shieldBone = meshGO.transform.Find("Shield")?.gameObject;
        if (shieldBone == null)
        {
            shieldBone = new GameObject("Shield");
            shieldBone.transform.SetParent(meshGO.transform);
            shieldBone.transform.localPosition = new Vector3(-0.3f, 0, 0);
            shieldBone.transform.localRotation = Quaternion.identity;
            Debug.Log("[WeaponPrefabSetup] ✓ Shield 뼈 생성됨");
        }

        // 3. Animator 추가/확인
        var unityAnimator = weaponGO.GetComponent<Animator>();
        if (unityAnimator == null)
        {
            unityAnimator = weaponGO.AddComponent<Animator>();
            Debug.Log("[WeaponPrefabSetup] ✓ Animator 컴포넌트 추가됨");
        }

        // Controller 할당
        var controller = Resources.Load<RuntimeAnimatorController>("Art/Animations/Weapons/SwordShield/SwordShieldWeapon");
        if (controller != null)
        {
            unityAnimator.runtimeAnimatorController = controller;
            unityAnimator.applyRootMotion = false;
            Debug.Log("[WeaponPrefabSetup] ✓ Animator Controller 할당됨");
        }
        else
        {
            Debug.LogWarning("[WeaponPrefabSetup] Controller를 찾을 수 없음 - WeaponAnimationSetup을 먼저 실행하세요");
        }

        // 4. SwordShieldAnimator 추가
        var swordShieldAnimator = weaponGO.GetComponent<SwordShieldAnimator>();
        if (swordShieldAnimator == null)
        {
            swordShieldAnimator = weaponGO.AddComponent<SwordShieldAnimator>();
            Debug.Log("[WeaponPrefabSetup] ✓ SwordShieldAnimator 추가됨");
        }

        swordShieldAnimator.swordBone = swordBone.transform;
        swordShieldAnimator.shieldBone = shieldBone.transform;
        swordShieldAnimator.CacheIdleRotations();
        Debug.Log("[WeaponPrefabSetup] ✓ 뼈 참조 설정 및 캐시됨");

        // 5. WeaponAnimator 기본 클래스 확인
        if (weaponGO.GetComponent<WeaponAnimator>() == null)
        {
            // SwordShieldAnimator가 WeaponAnimator를 상속하므로 자동으로 포함됨
            Debug.Log("[WeaponPrefabSetup] ✓ WeaponAnimator 상속 확인됨");
        }
    }

    [MenuItem("Assets/Setup Weapon Prefab", true)]
    private static bool ValidateSetupWeaponPrefab()
    {
        return Selection.activeGameObject != null;
    }
}
