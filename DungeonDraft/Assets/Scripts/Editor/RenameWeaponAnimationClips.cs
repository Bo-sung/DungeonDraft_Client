using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using System.Collections.Generic;

public class RenameWeaponAnimationClips
{
    [MenuItem("Tools/Rename Weapon Animation Clips")]
    public static void RenameAnimationClips()
    {
        string[] weaponFolders = new[]
        {
            "Assets/Art/Animations/Weapons/SwordShield",
            "Assets/Art/Animations/Weapons/Great Sword Pack",
            "Assets/Art/Animations/Weapons/Pro Longbow Pack",
            "Assets/Art/Animations/Weapons/Pro Melee Axe Pack",
            "Assets/Art/Animations/Weapons/Pistol_Handgun Locomotion Pack"
        };

        var fileNameToClipNameDict = new Dictionary<string, string>()
        {
            { "unarmed idle", "UnarmedIdle" },
            { "unarmed walk", "UnarmedWalk" },
            { "unarmed run", "UnarmedRun" },
            { "unarmed jump", "UnarmedJump" },
            { "unarmed turn", "UnarmedTurn" },
            { "unarmed equip", "UnarmedEquip" },
            { "crouch to stand", "StandUp" },
            { "kneel to stand", "StandUp" },
            { "stand to kneel", "KneelDown" },
            { "kneeling idle", "KneelIdle" },
            { "block idle", "BlockIdle" },
            { "aim overdraw", "AimOverdraw" },
            { "aim walk", "AimWalk" },
            { "draw arrow", "DrawArrow" },
            { "draw sword", "DrawWeapon" },
            { "sheath sword", "SheathWeapon" },
            { "equip", "DrawWeapon" },
            { "disarm", "SheathWeapon" },
            { "recoil", "AttackPrimary" }, 
            { "shoot", "AttackPrimary" },
            { "attack", "AttackPrimary" },
            { "block", "AttackSecondary" },
            { "slash", "Slash" },
            { "180 turn", "Turn180" },
            { "turn 90", "Turn90" },
            { "turn", "Turn" },
            { "walk", "Walk" },
            { "run", "Run" },
            { "jump", "Jump" },
            { "death", "Death" },
            { "impact", "Impact" },
            { "react", "Impact" },
            { "casting", "Casting" },
            { "kick", "Kick" },
            { "strafe", "Strafe" },
            { "crouch", "Crouch" },
            { "crouching", "Crouching" },
            { "power up", "PowerUp" },
            { "dodge", "Dash" },
            { "dive", "Dive" },
            { "aim", "Aim" },
            { "fall", "Fall" },
            { "taunt", "Taunt" },
            { "kneel", "Kneel" },
            { "idle", "Idle" }
        };

        // 긴 문자열 먼저 매칭되도록 정렬 (예: "180 turn" → "turn")
        var fileNameToClipName = new List<KeyValuePair<string, string>>(fileNameToClipNameDict);
        fileNameToClipName.Sort((a, b) => b.Key.Length.CompareTo(a.Key.Length));

        int changedCount = 0;

        foreach (string folderPath in weaponFolders)
        {
            string[] allAssets = AssetDatabase.FindAssets("", new[] { folderPath });

            foreach (string guid in allAssets)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);

                if (!assetPath.EndsWith(".fbx"))
                    continue;

                string fileName = Path.GetFileNameWithoutExtension(assetPath).ToLower();

                ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
                if (importer == null)
                    continue;

                // Step 1: Generic으로 변경 (clipAnimations에 접근하기 위해)
                importer.animationType = ModelImporterAnimationType.Generic;
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

                // Step 2: defaultClipAnimations에서 클립 가져오기
                importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
                if (importer?.defaultClipAnimations == null || importer.defaultClipAnimations.Length == 0)
                {
                    // 클립이 없으면 Legacy 타입으로만 설정
                    importer.animationType = ModelImporterAnimationType.Legacy;
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                    continue;
                }

                // defaultClipAnimations를 clipAnimations에 복사
                ModelImporterClipAnimation[] clips = new ModelImporterClipAnimation[importer.defaultClipAnimations.Length];
                System.Array.Copy(importer.defaultClipAnimations, clips, importer.defaultClipAnimations.Length);
                bool changed = false;

                // Step 3: 클립 이름 변경 (무기명_클립명 형식)
                string weaponPrefix = ExtractWeaponPrefix(folderPath);

                foreach (ModelImporterClipAnimation clip in clips)
                {
                    foreach (var mapping in fileNameToClipName)
                    {
                        if (fileName.Contains(mapping.Key))
                        {
                            string newName = $"{weaponPrefix}_{mapping.Value}";
                            if (clip.name != newName)
                            {
                                DLog.Info($"Renaming {assetPath}: '{clip.name}' → '{newName}'");
                                clip.name = newName;
                                changed = true;
                                changedCount++;
                            }
                            break;
                        }
                    }
                }

                if (changed)
                {
                    importer.clipAnimations = clips;
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                }

                // Step 4: Legacy 타입으로 변경 (Animation 컴포넌트에서 AddClip() 사용 가능)
                importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
                importer.animationType = ModelImporterAnimationType.Legacy;
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            }
        }

        EditorUtility.DisplayDialog("Complete", $"Renamed {changedCount} animation clips in total", "OK");
        AssetDatabase.Refresh();
    }

    private static string ExtractWeaponPrefix(string folderPath)
    {
        // "Assets/Art/Animations/Weapons/SwordShield" → "SwordShield"
        string[] parts = folderPath.Split('/');
        if (parts.Length > 0)
        {
            string weaponFolder = parts[parts.Length - 1];
            return weaponFolder;
        }
        return "Weapon";
    }
}
