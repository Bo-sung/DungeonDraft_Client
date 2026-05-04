#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDPrefabGenerator
{
    private const string PrefabFolder = "Assets/Resources/Prefabs/UI";

    [MenuItem("DungeonDraft/Generate/UI/Prefabs/All")]
    public static void GenerateAllPrefabs()
    {
        DLog.Info("[HUDPrefabGenerator] 모든 UI 프리펩 생성 시작");
        EnsureFolder(PrefabFolder);
        GenerateUIHUDPrefab();
        GeneratePlayerHealthBarPrefab();
        GenerateMinionHealthBarPrefab();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        DLog.Info("[HUDPrefabGenerator] ✅ 모든 UI 프리펩 생성 완료");
    }

    [MenuItem("DungeonDraft/Generate/UI/Prefabs/UIHUD")]
    public static void GenerateUIHUDPrefabOnly()
    {
        ExecuteGeneration("UIHUD", GenerateUIHUDPrefab);
    }

    [MenuItem("DungeonDraft/Generate/UI/Prefabs/PlayerHealthBar")]
    public static void GeneratePlayerHealthBarPrefabOnly()
    {
        ExecuteGeneration("PlayerHealthBar", GeneratePlayerHealthBarPrefab);
    }

    [MenuItem("DungeonDraft/Generate/UI/Prefabs/MinionHealthBar")]
    public static void GenerateMinionHealthBarPrefabOnly()
    {
        ExecuteGeneration("MinionHealthBar", GenerateMinionHealthBarPrefab);
    }

    // ────────────────────────────────────────

    private static void ExecuteGeneration(string name, System.Action action)
    {
        DLog.Info($"[HUDPrefabGenerator] {name} 프리펩 생성 중...");
        EnsureFolder(PrefabFolder);
        action();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        DLog.Info($"[HUDPrefabGenerator] ✅ {name} 프리펩 생성 완료");
    }

    // ────────────────────────────────────────

    /// <summary>UIHUD 메인 프리펩 생성</summary>
    private static void GenerateUIHUDPrefab()
    {
        // 루트 패널 생성
        var uiHUDGO = new GameObject("UIHUD");
        var panelImage = uiHUDGO.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0);
        var rectTransform = uiHUDGO.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(1, 1);
        rectTransform.anchorMax = new Vector2(1, 1);
        rectTransform.pivot = new Vector2(1, 1);
        rectTransform.anchoredPosition = new Vector2(-20, -20);
        rectTransform.sizeDelta = new Vector2(240, 80);

        // playerHealthBar 자식 생성
        var playerHealthBarGO = new GameObject("playerHealthBar");
        playerHealthBarGO.transform.SetParent(uiHUDGO.transform, false);
        var phbImage = playerHealthBarGO.AddComponent<Image>();
        phbImage.color = new Color(0, 0, 0, 0.5f);
        var phbRect = playerHealthBarGO.GetComponent<RectTransform>();
        phbRect.sizeDelta = new Vector2(200, 60);
        phbRect.anchoredPosition = Vector2.zero;

        // playerHealthBar 내부: Slider
        var sliderGO = new GameObject("hpSlider");
        sliderGO.transform.SetParent(playerHealthBarGO.transform, false);
        var slider = sliderGO.AddComponent<Slider>();
        var sliderRect = sliderGO.GetComponent<RectTransform>();
        sliderRect.sizeDelta = new Vector2(180, 20);
        sliderRect.anchoredPosition = new Vector2(0, 15);

        // Slider Background
        var bgGO = new GameObject("Background");
        bgGO.transform.SetParent(sliderGO.transform, false);
        var bgImage = bgGO.AddComponent<Image>();
        bgImage.color = new Color(0.1f, 0.1f, 0.1f, 1f);
        var bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Slider Fill
        var fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(sliderGO.transform, false);
        var fillImage = fillGO.AddComponent<Image>();
        fillImage.color = new Color(0.2f, 0.8f, 0.2f, 1f);
        var fillRect = fillGO.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.sizeDelta = Vector2.zero;

        slider.fillRect = fillRect;
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 100;

        // playerHealthBar 내부: Text
        var textGO = new GameObject("hpText");
        textGO.transform.SetParent(playerHealthBarGO.transform, false);
        var tmpText = textGO.AddComponent<TextMeshProUGUI>();
        tmpText.text = "100 / 100";
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.fontSize = 20;
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(180, 20);
        textRect.anchoredPosition = new Vector2(0, -15);

        // playerHealthBar에 UIElement_playerHealthBar 컴포넌트 추가
        playerHealthBarGO.AddComponent<UIElement_playerHealthBar>();

        // MinionHealthBarManager 자식 생성
        var managerGO = new GameObject("MinionHealthBarManager");
        managerGO.transform.SetParent(uiHUDGO.transform, false);
        managerGO.AddComponent<MinionHealthBarManager>();

        // MinionHealthBarPool을 Manager의 자식으로 생성
        var poolGO = new GameObject("MinionHealthBarPool");
        poolGO.transform.SetParent(managerGO.transform, false);
        poolGO.AddComponent<MinionHealthBarPool>();

        // UIHUD에 UIHUD.cs 컴포넌트 추가
        uiHUDGO.AddComponent<UIHUD>();

        // 프리펩으로 저장
        string prefabPath = $"{PrefabFolder}/UIHUD.prefab";
        PrefabUtility.SaveAsPrefabAsset(uiHUDGO, prefabPath);
        Object.DestroyImmediate(uiHUDGO);

        DLog.Info($"[HUDPrefabGenerator] ✓ UIHUD 프리펩 생성: {prefabPath}");
    }

    // ────────────────────────────────────────

    /// <summary>playerHealthBar 프리펩 생성 (UIHUD의 자식으로 사용)</summary>
    private static void GeneratePlayerHealthBarPrefab()
    {
        // 루트 패널 생성
        var playerHealthBarGO = new GameObject("playerHealthBar");
        var panelImage = playerHealthBarGO.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.5f);
        var rectTransform = playerHealthBarGO.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(200, 60);

        // Slider 생성
        var sliderGO = new GameObject("hpSlider");
        sliderGO.transform.SetParent(playerHealthBarGO.transform, false);
        var slider = sliderGO.AddComponent<Slider>();
        var sliderRect = sliderGO.GetComponent<RectTransform>();
        sliderRect.sizeDelta = new Vector2(180, 20);
        sliderRect.anchoredPosition = new Vector2(0, 15);

        // Slider Background
        var bgGO = new GameObject("Background");
        bgGO.transform.SetParent(sliderGO.transform, false);
        var bgImage = bgGO.AddComponent<Image>();
        bgImage.color = new Color(0.1f, 0.1f, 0.1f, 1f);
        var bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Slider Fill
        var fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(sliderGO.transform, false);
        var fillImage = fillGO.AddComponent<Image>();
        fillImage.color = new Color(0.2f, 0.8f, 0.2f, 1f);
        var fillRect = fillGO.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.sizeDelta = Vector2.zero;

        slider.fillRect = fillRect;
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 100;

        // Text 생성
        var textGO = new GameObject("hpText");
        textGO.transform.SetParent(playerHealthBarGO.transform, false);
        var tmpText = textGO.AddComponent<TextMeshProUGUI>();
        tmpText.text = "100 / 100";
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.fontSize = 20;
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(180, 20);
        textRect.anchoredPosition = new Vector2(0, -15);

        // UIElement_playerHealthBar 컴포넌트 추가
        playerHealthBarGO.AddComponent<UIElement_playerHealthBar>();

        // 프리펩으로 저장
        string prefabPath = $"{PrefabFolder}/playerHealthBar.prefab";
        PrefabUtility.SaveAsPrefabAsset(playerHealthBarGO, prefabPath);
        Object.DestroyImmediate(playerHealthBarGO);

        DLog.Info($"[HUDPrefabGenerator] ✓ playerHealthBar 프리펩 생성: {prefabPath}");
    }

    // ────────────────────────────────────────

    /// <summary>MinionHealthBar 프리펩 생성 (독립 프리펩)</summary>
    private static void GenerateMinionHealthBarPrefab()
    {
        // 루트 패널 생성
        var minionHealthBarGO = new GameObject("MinionHealthBar");
        var panelImage = minionHealthBarGO.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.5f);
        var rectTransform = minionHealthBarGO.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(100, 20);

        // Slider 생성
        var sliderGO = new GameObject("hpSlider");
        sliderGO.transform.SetParent(minionHealthBarGO.transform, false);
        var slider = sliderGO.AddComponent<Slider>();
        var sliderRect = sliderGO.GetComponent<RectTransform>();
        sliderRect.sizeDelta = new Vector2(90, 15);

        // Slider Background
        var bgGO = new GameObject("Background");
        bgGO.transform.SetParent(sliderGO.transform, false);
        var bgImage = bgGO.AddComponent<Image>();
        bgImage.color = new Color(0.1f, 0.1f, 0.1f, 1f);
        var bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Slider Fill
        var fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(sliderGO.transform, false);
        var fillImage = fillGO.AddComponent<Image>();
        fillImage.color = new Color(1f, 0.2f, 0.2f, 1f);
        var fillRect = fillGO.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.sizeDelta = Vector2.zero;

        slider.fillRect = fillRect;
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 100;

        // Text 생성
        var textGO = new GameObject("hpText");
        textGO.transform.SetParent(minionHealthBarGO.transform, false);
        var tmpText = textGO.AddComponent<TextMeshProUGUI>();
        tmpText.text = "100 / 100";
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.fontSize = 12;
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(90, 15);
        textRect.anchoredPosition = Vector2.zero;

        // MinionHealthBarView 컴포넌트 추가
        var healthBarView = minionHealthBarGO.AddComponent<MinionHealthBarView>();
        healthBarView.name = "MinionHealthBarView";

        // 프리펩으로 저장
        string prefabPath = $"{PrefabFolder}/MinionHealthBar.prefab";
        PrefabUtility.SaveAsPrefabAsset(minionHealthBarGO, prefabPath);
        Object.DestroyImmediate(minionHealthBarGO);

        DLog.Info($"[HUDPrefabGenerator] ✓ MinionHealthBar 프리펩 생성: {prefabPath}");
    }

    // ────────────────────────────────────────

    private static void EnsureFolder(string folderPath)
    {
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            string parentPath = folderPath.Substring(0, folderPath.LastIndexOf('/'));
            string folderName = folderPath.Substring(folderPath.LastIndexOf('/') + 1);

            if (!AssetDatabase.IsValidFolder(parentPath))
                EnsureFolder(parentPath);

            AssetDatabase.CreateFolder(parentPath, folderName);
            DLog.Info($"[HUDPrefabGenerator] 폴더 생성: {folderPath}");
        }
    }
}
#endif
