using UnityEngine;
using UnityEditor;

public class FixWeaponMeshHierarchy
{
    [MenuItem("Assets/Fix Weapon Mesh Hierarchy", false, 21)]
    public static void FixWeaponHierarchy()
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

        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(assetPath);

        try
        {
            FixHierarchy(prefabInstance);
            PrefabUtility.SaveAsPrefabAsset(prefabInstance, assetPath);
            DLog.Info($"[FixWeaponMeshHierarchy] ✅ {selectedGO.name} 계층 구조 수정 완료!");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabInstance);
        }
    }

    private static void FixHierarchy(GameObject weaponGO)
    {
        // Sword와 Shield 뼈 찾기 (재귀 검색)
        var swordBone = FindChildByName(weaponGO.transform, "Sword");
        var shieldBone = FindChildByName(weaponGO.transform, "Shield");

        if (swordBone == null || shieldBone == null)
        {
            DLog.Error("[FixWeaponMeshHierarchy] Sword 또는 Shield 뼈를 찾을 수 없음");
            return;
        }

        // SwordMesh와 ShieldMesh 찾기
        var swordMesh = weaponGO.transform.Find("SwordMesh")?.gameObject;
        var shieldMesh = weaponGO.transform.Find("ShieldMesh")?.gameObject;

        // SwordMesh를 Sword 뼈의 자식으로 옮기기
        if (swordMesh != null)
        {
            swordMesh.transform.SetParent(swordBone.transform);
            swordMesh.transform.localPosition = Vector3.zero;
            swordMesh.transform.localRotation = Quaternion.identity;
            DLog.Info("[FixWeaponMeshHierarchy] ✓ SwordMesh를 Sword 뼈의 자식으로 옮김");
        }
        else
        {
            DLog.Warning("[FixWeaponMeshHierarchy] SwordMesh를 찾을 수 없음");
        }

        // ShieldMesh를 Shield 뼈의 자식으로 옮기기
        if (shieldMesh != null)
        {
            shieldMesh.transform.SetParent(shieldBone.transform);
            shieldMesh.transform.localPosition = Vector3.zero;
            shieldMesh.transform.localRotation = Quaternion.identity;
            DLog.Info("[FixWeaponMeshHierarchy] ✓ ShieldMesh를 Shield 뼈의 자식으로 옮김");
        }
        else
        {
            DLog.Warning("[FixWeaponMeshHierarchy] ShieldMesh를 찾을 수 없음");
        }
    }

    private static Transform FindChildByName(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;

            var found = FindChildByName(child, name);
            if (found != null)
                return found;
        }
        return null;
    }

    [MenuItem("Assets/Fix Weapon Mesh Hierarchy", true)]
    private static bool ValidateFixWeaponHierarchy()
    {
        return Selection.activeGameObject != null;
    }
}
