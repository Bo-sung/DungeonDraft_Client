using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using System.Collections.Generic;

public class WeaponAnimationSetup
{
    private const string SWORD_SHIELD_ANIM_PATH = "Assets/Art/Animations/Weapons/SwordShield";
    private const string CONTROLLER_OUTPUT_PATH = "Assets/Resources/Art/Animations/Weapons/SwordShield/SwordShieldWeapon.controller";
    private const string CONTROLLER_RESOURCE_PATH = "Art/Animations/Weapons/SwordShield/SwordShieldWeapon";

    [MenuItem("DungeonDraft/Setup/Setup SwordShield Animations")]
    public static void SetupSwordShieldAnimations()
    {
        Debug.Log("[WeaponAnimationSetup] 검방패 애니메이션 설정 시작...");

        // 0. Resources 폴더 생성
        EnsureResourcesFolderExists();

        // 1. FBX 임포트 설정
        SetupFBXImportSettings();

        // 2. Animator Controller 생성
        CreateAnimatorController();

        Debug.Log("[WeaponAnimationSetup] ✅ 설정 완료!");
        AssetDatabase.Refresh();
    }

    private static void EnsureResourcesFolderExists()
    {
        string resourcesPath = "Assets/Resources/Art/Animations/Weapons/SwordShield";
        if (!Directory.Exists(resourcesPath))
        {
            Directory.CreateDirectory(resourcesPath);
            Debug.Log("[WeaponAnimationSetup] ✓ Resources 폴더 생성됨");
        }
    }

    private static void SetupFBXImportSettings()
    {
        Debug.Log("[WeaponAnimationSetup] FBX 임포트 설정 중...");

        string[] fbxFiles = Directory.GetFiles(SWORD_SHIELD_ANIM_PATH, "*.fbx");

        foreach (string fbxPath in fbxFiles)
        {
            ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
            if (importer == null) continue;

            // 애니메이션 활성화
            importer.importAnimation = true;

            // Generic 애니메이션 (Avatar 불필요)
            importer.animationType = ModelImporterAnimationType.Generic;

            // Avatar 설정 안 함 (무기용이므로 불필요)
            importer.avatarSetup = ModelImporterAvatarSetup.NoAvatar;

            importer.SaveAndReimport();
        }

        Debug.Log("[WeaponAnimationSetup] ✓ FBX 임포트 설정 완료");
    }

    private static void CreateAnimatorController()
    {
        Debug.Log("[WeaponAnimationSetup] Animator Controller 생성 중...");

        // 기존 controller 삭제
        if (File.Exists(CONTROLLER_OUTPUT_PATH))
        {
            AssetDatabase.DeleteAsset(CONTROLLER_OUTPUT_PATH);
        }

        // Controller 생성
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(CONTROLLER_OUTPUT_PATH);

        // 파라미터 추가
        controller.AddParameter(AnimatorParam.AttackPrimary, AnimatorControllerParameterType.Trigger);
        controller.AddParameter(AnimatorParam.AttackSecondary, AnimatorControllerParameterType.Trigger);
        controller.AddParameter(AnimatorParam.Dash, AnimatorControllerParameterType.Trigger);

        // State Machine 생성
        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

        // Idle 상태 생성
        var idleClip = FindAnimationClip("idle");
        AnimatorState idleState = stateMachine.AddState("Idle");
        idleState.motion = idleClip;
        idleState.timeParameterActive = false;

        // Attack 상태
        var attackClip = FindAnimationClip("attack");
        AnimatorState attackState = stateMachine.AddState("Attack");
        attackState.motion = attackClip;
        attackState.timeParameterActive = false;

        // Block 상태
        var blockClip = FindAnimationClip("block");
        AnimatorState blockState = stateMachine.AddState("Block");
        blockState.motion = blockClip;
        blockState.timeParameterActive = false;

        // Slash 상태 (Alternative attack)
        var slashClip = FindAnimationClip("slash");
        AnimatorState slashState = stateMachine.AddState("Slash");
        slashState.motion = slashClip;
        slashState.timeParameterActive = false;

        // Idle을 기본 상태로
        stateMachine.defaultState = idleState;

        // Transition 설정
        AddTransition(stateMachine, idleState, attackState, AnimatorParam.AttackPrimary, 0.1f);
        AddTransition(stateMachine, idleState, blockState, AnimatorParam.AttackSecondary, 0.1f);
        AddTransition(stateMachine, idleState, slashState, AnimatorParam.Dash, 0.1f);

        // Attack → Idle (자동 전환, 애니메이션 끝나면)
        var attackToIdle = idleState.AddTransition(attackState);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 1f;

        // Block → Idle
        var blockToIdle = idleState.AddTransition(blockState);
        blockToIdle.hasExitTime = true;
        blockToIdle.exitTime = 1f;

        // Slash → Idle
        var slashToIdle = idleState.AddTransition(slashState);
        slashToIdle.hasExitTime = true;
        slashToIdle.exitTime = 1f;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        Debug.Log("[WeaponAnimationSetup] ✓ Animator Controller 생성 완료");
        Debug.Log($"[WeaponAnimationSetup] Controller 경로: {CONTROLLER_OUTPUT_PATH}");
        Debug.Log($"[WeaponAnimationSetup] 리소스 경로: {CONTROLLER_RESOURCE_PATH}");
    }

    private static AnimationClip FindAnimationClip(string keyword)
    {
        string[] guids = AssetDatabase.FindAssets($"{keyword} t:AnimationClip", new[] { SWORD_SHIELD_ANIM_PATH });

        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            return AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        }

        Debug.LogWarning($"[WeaponAnimationSetup] '{keyword}' 애니메이션을 찾을 수 없음");
        return null;
    }

    private static void AddTransition(AnimatorStateMachine stateMachine, AnimatorState fromState, AnimatorState toState, string triggerName, float duration)
    {
        var transition = fromState.AddTransition(toState);
        transition.AddCondition(AnimatorConditionMode.If, 0, triggerName);
        transition.duration = duration;
        transition.hasExitTime = false;
    }
}
