using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIWeaponListItemSetup
{
    [MenuItem("DungeonDraft/Setup/Create UIElement_weaponListItem Prefab")]
    public static void CreateWeaponListItemPrefab()
    {
        string prefabPath = "Assets/Resources/UI/Prefabs/UIElement_weaponListItem.prefab";

        // Root GameObject
        GameObject root = new GameObject("UIElement_weaponListItem");
        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.sizeDelta = new Vector2(140, 180);

        root.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f, 1);
        root.AddComponent<LayoutElement>();

        Button button = root.AddComponent<Button>();
        button.targetGraphic = root.GetComponent<Image>();

        // icon (자식)
        GameObject iconObj = new GameObject("icon");
        iconObj.transform.SetParent(root.transform, false);
        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.sizeDelta = new Vector2(100, 100);
        iconRect.offsetMin = new Vector2(20, 60);
        iconRect.offsetMax = new Vector2(-20, -20);
        Image iconImage = iconObj.AddComponent<Image>();
        iconImage.color = Color.gray;

        // weaponName (자식)
        GameObject nameObj = new GameObject("weaponName");
        nameObj.transform.SetParent(root.transform, false);
        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.sizeDelta = new Vector2(100, 40);
        nameRect.offsetMin = new Vector2(20, 20);
        nameRect.offsetMax = new Vector2(-20, 0);
        TextMeshProUGUI weaponName = nameObj.AddComponent<TextMeshProUGUI>();
        weaponName.text = "Weapon";
        weaponName.alignment = TextAlignmentOptions.Center;
        weaponName.fontSize = 24;

        // selectedIndicator (자식)
        GameObject indicatorObj = new GameObject("selectedIndicator");
        indicatorObj.transform.SetParent(root.transform, false);
        RectTransform indicatorRect = indicatorObj.AddComponent<RectTransform>();
        indicatorRect.anchorMin = Vector2.zero;
        indicatorRect.anchorMax = Vector2.one;
        indicatorRect.offsetMin = Vector2.zero;
        indicatorRect.offsetMax = Vector2.zero;
        Image indicatorImage = indicatorObj.AddComponent<Image>();
        indicatorImage.color = new Color(1, 1, 0, 0.3f);
        indicatorObj.SetActive(false);

        // UIElement_weaponListItem 컴포넌트 추가
        UIElement_weaponListItem listItem = root.AddComponent<UIElement_weaponListItem>();

        // 직렬화된 필드 설정 (리플렉션 사용)
        var buttonField = typeof(UIElement_weaponListItem).GetField("button",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var iconField = typeof(UIElement_weaponListItem).GetField("icon",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var weaponNameField = typeof(UIElement_weaponListItem).GetField("weaponName",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var selectedIndicatorField = typeof(UIElement_weaponListItem).GetField("selectedIndicator",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        buttonField?.SetValue(listItem, button);
        iconField?.SetValue(listItem, iconImage);
        weaponNameField?.SetValue(listItem, weaponName);
        selectedIndicatorField?.SetValue(listItem, indicatorObj.transform);

        EditorUtility.SetDirty(listItem);

        // 폴더 생성
        string folderPath = "Assets/Resources/UI/Prefabs";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets/Resources/UI", "Prefabs");
        }

        // 프리팹으로 저장
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);

        AssetDatabase.Refresh();
        Debug.Log($"✓ Created UIElement_weaponListItem prefab at {prefabPath}");
    }
}
