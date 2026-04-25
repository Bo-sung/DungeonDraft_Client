using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;

public class SetupMixamoAnimation
{
    private const string XBOT_PATH = "Assets/Art/Animations/Weapons/SwordShield/X Bot.fbx";
    private const string AVATAR_OUTPUT_PATH = "Assets/Resources/Art/Animations/Weapons/SwordShield/SwordShieldAvatar.asset";
    private const string CONTROLLER_PATH = "Art/Animations/Weapons/SwordShield/SwordShieldWeapon";

    [MenuItem("DungeonDraft/Setup/Setup Mixamo Animation Complete")]
    public static void SetupComplete()
    {
        Debug.Log("[SetupMixamoAnimation] Mixamo 애니메이션 완전 설정 시작...");

        // 1. X Bot에서 Avatar 추출
        CreateAvatarFromXBot();

        // 2. Weapon Prefab에 Avatar 할당
        SetupWeaponWithAvatar();

        Debug.Log("[SetupMixamoAnimation] ✅ Mixamo 애니메이션 설정 완료!");
        AssetDatabase.Refresh();
    }

    private static void CreateAvatarFromXBot()
    {
        Debug.Log("[SetupMixamoAnimation] X Bot에서 Avatar 추출 중...");

        // X Bot FBX 로드
        var xbotModel = AssetDatabase.LoadAssetAtPath<GameObject>(XBOT_PATH);
        if (xbotModel == null)
        {
            Debug.LogError("[SetupMixamoAnimation] X Bot.fbx를 찾을 수 없음");
            return;
        }

        // FBX의 Avatar 찾기
        var avatars = AssetDatabase.LoadAllAssetRepresentationsAtPath(XBOT_PATH);
        Avatar xbotAvatar = null;

        foreach (var obj in avatars)
        {
            if (obj is Avatar)
            {
                xbotAvatar = obj as Avatar;
                break;
            }
        }

        if (xbotAvatar == null)
        {
            Debug.LogWarning("[SetupMixamoAnimation] X Bot의 Avatar를 찾을 수 없음. 새로 생성합니다.");
            // 수동으로 생성해야 할 수 있음
            return;
        }

        // Avatar 복사
        string outputDir = Path.GetDirectoryName(AVATAR_OUTPUT_PATH);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // 기존 파일 삭제
        if (File.Exists(AVATAR_OUTPUT_PATH))
        {
            AssetDatabase.DeleteAsset(AVATAR_OUTPUT_PATH);
        }

        // Avatar 복사
        string tempPath = "Assets/temp_avatar.asset";
        AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(xbotAvatar), tempPath);
        AssetDatabase.MoveAsset(tempPath, AVATAR_OUTPUT_PATH);
        AssetDatabase.SaveAssets();

        Debug.Log("[SetupMixamoAnimation] ✓ Avatar 생성 완료");
    }

    private static void SetupWeaponWithAvatar()
    {
        Debug.Log("[SetupMixamoAnimation] Weapon Prefab 설정 중...");

        var weaponPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Weapons/SwordShield.prefab");
        if (weaponPrefab == null)
        {
            Debug.LogError("[SetupMixamoAnimation] SwordShield.prefab을 찾을 수 없음");
            return;
        }

        // 프리펩 편집 모드
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents("Assets/Resources/Weapons/SwordShield.prefab");

        try
        {
            // Animator 찾기
            var animator = prefabInstance.GetComponent<Animator>();
            if (animator == null)
            {
                animator = prefabInstance.AddComponent<Animator>();
            }

            // Avatar 할당
            var avatar = AssetDatabase.LoadAssetAtPath<Avatar>(AVATAR_OUTPUT_PATH);
            if (avatar != null)
            {
                animator.avatar = avatar;
                Debug.Log("[SetupMixamoAnimation] ✓ Avatar 할당됨");
            }
            else
            {
                Debug.LogWarning("[SetupMixamoAnimation] Avatar를 할당할 수 없음");
            }

            // Controller 할당
            var controller = Resources.Load<RuntimeAnimatorController>(CONTROLLER_PATH);
            if (controller != null)
            {
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                Debug.Log("[SetupMixamoAnimation] ✓ Controller 할당됨");
            }

            // SwordShieldAnimator 제거 (더 이상 필요 없음)
            var oldAnimator = prefabInstance.GetComponent<SwordShieldAnimator>();
            if (oldAnimator != null)
            {
                Object.DestroyImmediate(oldAnimator);
                Debug.Log("[SetupMixamoAnimation] ✓ SwordShieldAnimator 제거 (Animator 기반으로 전환)");
            }

            // WeaponAnimator만 유지 (트리거 전달용)
            if (prefabInstance.GetComponent<WeaponAnimator>() == null)
            {
                prefabInstance.AddComponent<WeaponAnimator>();
            }

            PrefabUtility.SaveAsPrefabAsset(prefabInstance, "Assets/Resources/Weapons/SwordShield.prefab");
            Debug.Log("[SetupMixamoAnimation] ✓ Prefab 저장됨");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabInstance);
        }
    }
}
