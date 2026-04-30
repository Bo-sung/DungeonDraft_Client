using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class UIWeaponSelectSetup
{
    [MenuItem("DungeonDraft/Setup/Configure UIWeaponSelect ScrollView")]
    public static void ConfigureWeaponSelectScrollView()
    {
        var prefabPath = "Assets/Resources/Prefabs/UI/UIWeaponSelect.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

        if (prefab == null)
        {
            Debug.LogError($"[UIWeaponSelectSetup] 프리펩을 찾을 수 없음: {prefabPath}");
            return;
        }

        var root = prefab;
        var weaponListArea = root.transform.Find("UIWeaponSelect/WeaponListArea");

        if (weaponListArea == null)
        {
            Debug.LogWarning("[UIWeaponSelectSetup] WeaponListArea를 찾을 수 없음");
            return;
        }

        var weaponListView = weaponListArea.Find("weaponListView");

        if (weaponListView == null)
        {
            Debug.LogWarning("[UIWeaponSelectSetup] weaponListView를 찾을 수 없음");
            return;
        }

        // weaponListView를 ScrollRect로 감싸기
        var scrollRectGO = new GameObject("ScrollRect_weaponList");
        scrollRectGO.transform.SetParent(weaponListArea);
        scrollRectGO.transform.SetAsFirstSibling();

        var scrollRectTransform = scrollRectGO.AddComponent<RectTransform>();
        scrollRectTransform.anchorMin = Vector2.zero;
        scrollRectTransform.anchorMax = Vector2.one;
        scrollRectTransform.offsetMin = Vector2.zero;
        scrollRectTransform.offsetMax = Vector2.zero;

        var scrollRect = scrollRectGO.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;
        scrollRect.inertia = true;
        scrollRect.decelerationRate = 0.95f;
        scrollRect.scrollSensitivity = 1f;

        // weaponListView를 ScrollRect의 Content로 설정
        weaponListView.SetParent(scrollRectGO.transform);
        scrollRect.content = weaponListView.GetComponent<RectTransform>();

        // weaponListView의 RectTransform 설정
        var listViewRect = weaponListView.GetComponent<RectTransform>();
        listViewRect.anchorMin = new Vector2(0, 1);
        listViewRect.anchorMax = new Vector2(1, 1);
        listViewRect.pivot = new Vector2(0.5f, 1);
        listViewRect.offsetMin = Vector2.zero;
        listViewRect.offsetMax = Vector2.zero;

        // VerticalLayoutGroup 설정 확인 및 수정
        var layoutGroup = weaponListView.GetComponent<VerticalLayoutGroup>();
        if (layoutGroup == null)
        {
            layoutGroup = weaponListView.gameObject.AddComponent<VerticalLayoutGroup>();
        }

        layoutGroup.childForceExpandHeight = false;
        layoutGroup.childForceExpandWidth = true;
        layoutGroup.padding = new RectOffset(10, 10, 10, 10);
        layoutGroup.spacing = 10;

        // 각 자식 아이템에 Layout Element 설정
        foreach (Transform child in weaponListView)
        {
            var layoutElement = child.GetComponent<LayoutElement>();
            if (layoutElement == null)
            {
                layoutElement = child.gameObject.AddComponent<LayoutElement>();
            }
            layoutElement.preferredHeight = 80;
            layoutElement.preferredWidth = -1; // 자동
        }

        // Content Size Fitter 추가 - Preferred Size 사용
        var contentSizeFitter = weaponListView.GetComponent<ContentSizeFitter>();
        if (contentSizeFitter == null)
        {
            contentSizeFitter = weaponListView.gameObject.AddComponent<ContentSizeFitter>();
        }
        contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Layout 강제 재계산 (에디터에서 저장 시 자동 적용)

        // ScrollRect에 Mask 추가
        var mask = scrollRectGO.GetComponent<Mask>();
        if (mask == null)
        {
            mask = scrollRectGO.AddComponent<Mask>();
        }
        mask.showMaskGraphic = false;

        PrefabUtility.SavePrefabAsset(prefab);
        AssetDatabase.Refresh();

        Debug.Log("[UIWeaponSelectSetup] UIWeaponSelect ScrollView 설정 완료!");
    }
}
