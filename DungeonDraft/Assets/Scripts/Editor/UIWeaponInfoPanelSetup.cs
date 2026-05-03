using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIWeaponInfoPanelSetup
{
    [MenuItem("DungeonDraft/Setup/Create UIElement_weaponInfoPanel Prefab")]
    public static void CreateWeaponInfoPanelPrefab()
    {
        string prefabPath = "Assets/Resources/UI/Prefabs/UIElement_weaponInfoPanel.prefab";

        // Root GameObject
        GameObject root = new GameObject("UIElement_weaponInfoPanel");
        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.sizeDelta = new Vector2(300, 200);

        Image bg = root.AddComponent<Image>();
        bg.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);

        VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = false;
        layout.spacing = 10;
        layout.padding = new RectOffset(15, 15, 15, 15);

        // infoWeaponName
        GameObject weaponNameObj = new GameObject("infoWeaponName");
        weaponNameObj.transform.SetParent(root.transform, false);
        RectTransform weaponNameRect = weaponNameObj.AddComponent<RectTransform>();
        weaponNameRect.sizeDelta = new Vector2(270, 40);
        TextMeshProUGUI weaponName = weaponNameObj.AddComponent<TextMeshProUGUI>();
        weaponName.text = "무기명";
        weaponName.fontSize = 28;
        weaponName.fontStyle = FontStyles.Bold;

        // infoPrimaryDamage
        GameObject primaryDamageObj = new GameObject("infoPrimaryDamage");
        primaryDamageObj.transform.SetParent(root.transform, false);
        RectTransform primaryDamageRect = primaryDamageObj.AddComponent<RectTransform>();
        primaryDamageRect.sizeDelta = new Vector2(270, 30);
        TextMeshProUGUI primaryDamage = primaryDamageObj.AddComponent<TextMeshProUGUI>();
        primaryDamage.text = "주공격 데미지: 0";
        primaryDamage.fontSize = 20;

        // infoSecondaryDamage
        GameObject secondaryDamageObj = new GameObject("infoSecondaryDamage");
        secondaryDamageObj.transform.SetParent(root.transform, false);
        RectTransform secondaryDamageRect = secondaryDamageObj.AddComponent<RectTransform>();
        secondaryDamageRect.sizeDelta = new Vector2(270, 30);
        TextMeshProUGUI secondaryDamage = secondaryDamageObj.AddComponent<TextMeshProUGUI>();
        secondaryDamage.text = "보조공격 데미지: 0";
        secondaryDamage.fontSize = 20;

        // infoAttackSpeed
        GameObject attackSpeedObj = new GameObject("infoAttackSpeed");
        attackSpeedObj.transform.SetParent(root.transform, false);
        RectTransform attackSpeedRect = attackSpeedObj.AddComponent<RectTransform>();
        attackSpeedRect.sizeDelta = new Vector2(270, 30);
        TextMeshProUGUI attackSpeed = attackSpeedObj.AddComponent<TextMeshProUGUI>();
        attackSpeed.text = "공격 속도: 0.0s";
        attackSpeed.fontSize = 20;

        // UIElement_weaponInfoPanel 컴포넌트 추가
        UIElement_weaponInfoPanel infoPanel = root.AddComponent<UIElement_weaponInfoPanel>();

        // 필드 설정 (리플렉션)
        var weaponNameField = typeof(UIElement_weaponInfoPanel).GetField("infoWeaponName",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var primaryDamageField = typeof(UIElement_weaponInfoPanel).GetField("infoPrimaryDamage",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var secondaryDamageField = typeof(UIElement_weaponInfoPanel).GetField("infoSecondaryDamage",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var attackSpeedField = typeof(UIElement_weaponInfoPanel).GetField("infoAttackSpeed",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        weaponNameField?.SetValue(infoPanel, weaponName);
        primaryDamageField?.SetValue(infoPanel, primaryDamage);
        secondaryDamageField?.SetValue(infoPanel, secondaryDamage);
        attackSpeedField?.SetValue(infoPanel, attackSpeed);

        EditorUtility.SetDirty(infoPanel);

        // 폴더 생성
        string folderPath = "Assets/Resources/UI/Prefabs";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets/Resources/UI", "Prefabs");
        }

        // 프리펩으로 저장
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);

        AssetDatabase.Refresh();
        DLog.Info($"✓ Created UIElement_weaponInfoPanel prefab at {prefabPath}");
    }
}
