using UnityEngine;
using UnityEditor;

public class SetupWeaponWithXBot
{
    [MenuItem("DungeonDraft/Setup/Setup Weapon With Invisible XBot")]
    public static void Setup()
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
            EditorUtility.DisplayDialog("오류", "프리펍을 선택해주세요", "확인");
            return;
        }

        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(assetPath);

        try
        {
            SetupInternal(prefabInstance);
            PrefabUtility.SaveAsPrefabAsset(prefabInstance, assetPath);
            Debug.Log($"[SetupWeaponWithXBot] ✅ {selectedGO.name} 설정 완료!");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabInstance);
        }
    }

    private static void SetupInternal(GameObject weaponGO)
    {
        Debug.Log("[SetupWeaponWithXBot] 투명한 X Bot 캐릭터 추가 중...");

        // X Bot FBX 로드
        var xbotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Animations/Weapons/SwordShield/X Bot.fbx");
        if (xbotPrefab == null)
        {
            Debug.LogError("[SetupWeaponWithXBot] X Bot.fbx를 찾을 수 없음");
            return;
        }

        // 기존 X Bot 제거
        var oldXBot = weaponGO.transform.Find("X Bot")?.gameObject;
        if (oldXBot != null)
        {
            Object.DestroyImmediate(oldXBot);
        }

        // X Bot 인스턴스 생성
        var xbotInstance = PrefabUtility.InstantiatePrefab(xbotPrefab, weaponGO.transform) as GameObject;
        xbotInstance.name = "X Bot";
        xbotInstance.transform.localPosition = Vector3.zero;
        xbotInstance.transform.localRotation = Quaternion.identity;

        // X Bot 메시 투명화
        MakeTransparent(xbotInstance);
        Debug.Log("[SetupWeaponWithXBot] ✓ X Bot 투명화 완료");

        // Animator 설정
        var animator = xbotInstance.GetComponent<Animator>();
        if (animator == null)
        {
            animator = xbotInstance.AddComponent<Animator>();
        }

        // Controller 할당
        var controller = Resources.Load<RuntimeAnimatorController>("Art/Animations/Weapons/SwordShield/SwordShieldWeapon");
        if (controller != null)
        {
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            Debug.Log("[SetupWeaponWithXBot] ✓ Animator Controller 할당됨");
        }

        // 손 본 찾기
        var rightHand = FindBoneByName(xbotInstance.transform, "RightHand");
        var leftHand = FindBoneByName(xbotInstance.transform, "LeftHand");

        // SwordMesh와 ShieldMesh를 손에 연결
        var swordMesh = weaponGO.transform.Find("SwordMesh")?.gameObject;
        var shieldMesh = weaponGO.transform.Find("ShieldMesh")?.gameObject;

        if (rightHand != null && swordMesh != null)
        {
            swordMesh.transform.SetParent(rightHand.transform);
            swordMesh.transform.localPosition = Vector3.zero;
            swordMesh.transform.localRotation = Quaternion.identity;
            Debug.Log("[SetupWeaponWithXBot] ✓ SwordMesh를 RightHand에 연결");
        }

        if (leftHand != null && shieldMesh != null)
        {
            shieldMesh.transform.SetParent(leftHand.transform);
            shieldMesh.transform.localPosition = Vector3.zero;
            shieldMesh.transform.localRotation = Quaternion.identity;
            Debug.Log("[SetupWeaponWithXBot] ✓ ShieldMesh를 LeftHand에 연결");
        }

        // WeaponAnimator만 유지
        var weaponAnimator = weaponGO.GetComponent<WeaponAnimator>();
        if (weaponAnimator == null)
        {
            weaponGO.AddComponent<WeaponAnimator>();
        }

        // 불필요한 컴포넌트 제거
        var swordShieldAnimator = weaponGO.GetComponent<SwordShieldAnimator>();
        if (swordShieldAnimator != null)
        {
            Object.DestroyImmediate(swordShieldAnimator);
            Debug.Log("[SetupWeaponWithXBot] ✓ SwordShieldAnimator 제거");
        }

        Debug.Log("[SetupWeaponWithXBot] ✓ 설정 완료");
    }

    private static void MakeTransparent(GameObject gameObject)
    {
        // 모든 MeshRenderer를 찾아서 투명화
        var renderers = gameObject.GetComponentsInChildren<MeshRenderer>();
        foreach (var renderer in renderers)
        {
            renderer.enabled = false;
        }

        // SkinnedMeshRenderer도 투명화
        var skinnedRenderers = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (var renderer in skinnedRenderers)
        {
            renderer.enabled = false;
        }
    }

    private static Transform FindBoneByName(Transform parent, string boneName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == boneName)
                return child;

            var found = FindBoneByName(child, boneName);
            if (found != null)
                return found;
        }
        return null;
    }

    [MenuItem("DungeonDraft/Setup/Setup Weapon With Invisible XBot", true)]
    private static bool ValidateSetup()
    {
        return Selection.activeGameObject != null;
    }
}
