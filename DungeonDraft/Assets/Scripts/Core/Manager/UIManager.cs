using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// UI 愿由?(紐⑤끂?깃???
///
/// ??븷:
/// - 寃뚯엫 ?꾩껜 UI ?앹꽦/?④?/??젣 愿由?
/// - ???꾪솚 ?쒖뿉???좎? (DontDestroyOnLoad)
/// - ?ㅼ젙李? ?몃깽?좊━ ???ъ궗??UI 愿由?
/// </summary>
public class UIManager : MonoBehaviour
{
    public enum UIType
    {
        MainMenu,
        Settings,
        Inventory,
        Pause,
        WeaponSelect,
        RewardSelect,
        GameOver,
        HUD
    }

    private static UIManager instance;
    public static UIManager Instance => instance;

    // UI ?꾨━??寃쎈줈 (Resources ?대뜑 湲곗?)
    private readonly Dictionary<UIType, string> uiPrefabPaths = new()
    {
        { UIType.MainMenu, "Prefabs/UI/UITitle" },
        { UIType.Settings, "Prefabs/UI/UISettings" },
        { UIType.Inventory, "Prefabs/UI/UIInventory" },
        { UIType.Pause, "Prefabs/UI/UIPause" },
        { UIType.WeaponSelect, "Prefabs/UI/UIWeaponSelect" },
        { UIType.RewardSelect, "Prefabs/UI/UIRewardSelect" },
        { UIType.GameOver, "Prefabs/UI/UIGameOver" },
        { UIType.HUD, "Prefabs/UI/UIHUD" }
    };

    // ?앹꽦??UI ??μ냼
    private Dictionary<UIType, GameObject> activeUIs = new();
    private Dictionary<UIType, UIBase> uiControllers = new();

    // UI Canvas (遺紐?
    private Canvas uiCanvas;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // EventSystem 李얘린 (?놁쑝硫??앹꽦)
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();
            eventSystemGO.AddComponent<StandaloneInputModule>();
            DLog.Info("[UIManager] EventSystem ?앹꽦");
        }

        // Canvas 李얘린 (?놁쑝硫??앹꽦)
        uiCanvas = FindFirstObjectByType<Canvas>();
        if (uiCanvas == null)
        {
            var canvasGO = new GameObject("UICanvas");
            canvasGO.transform.SetParent(transform);
            uiCanvas = canvasGO.AddComponent<Canvas>();
            uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<GraphicRaycaster>();
        }

        DLog.Info("[UIManager] 珥덇린???꾨즺");
    }

    // ?? UI ?앹꽦 ????????????????????????????

    /// <summary>UI ?앹꽦 (?놁쑝硫??앹꽦, ?덉쑝硫??ъ궗??</summary>
    public void CreateUI(UIType uiType)
    {
        // ?대? ?앹꽦?섏뼱 ?덉쑝硫?show留?
        if (activeUIs.ContainsKey(uiType))
        {
            Show(uiType);
            return;
        }

        if (!uiPrefabPaths.ContainsKey(uiType))
        {
            DLog.Error($"[UIManager] {uiType}???꾨━??寃쎈줈媛 ?ㅼ젙?섏? ?딆쓬");
            return;
        }

        string prefabPath = uiPrefabPaths[uiType];
        GameObject prefab = ResourceManager.Instance.Load<GameObject>(prefabPath);

        if (prefab == null)
        {
            DLog.Error($"[UIManager] {prefabPath}瑜?李얠쓣 ???놁쓬");
            return;
        }

        // UI ?앹꽦
        GameObject uiInstance = Instantiate(prefab, uiCanvas.transform);
        activeUIs[uiType] = uiInstance;

        // UIBase 而⑦듃濡ㅻ윭 李얘린
        UIBase controller = uiInstance.GetComponent<UIBase>();
        if (controller != null)
            uiControllers[uiType] = controller;

        DLog.Info($"[UIManager] {uiType} UI ?앹꽦");
    }

    // ?? UI ?쒖떆/?④? ???????????????????????

    /// <summary>UI ?쒖떆</summary>
    public void Show(UIType uiType, UIBase.IUIData data = null)
    {
        // ?놁쑝硫?癒쇱? ?앹꽦
        if (!activeUIs.ContainsKey(uiType))
        {
            CreateUI(uiType);
        }

        GameObject uiGO = activeUIs.TryGetValue(uiType, out var go) ? go : null;
        if (uiGO != null)
        {
            uiGO.SetActive(true);

            // UIBase 肄쒕갚
            if (uiControllers.TryGetValue(uiType, out UIBase controller))
            {
                if (data != null)
                    controller.Init(data);
                else
                    controller.Init();
                controller.OnShow();
            }

            DLog.Info($"[UIManager] {uiType} UI ?쒖떆");
        }
    }

    /// <summary>UI ?④?</summary>
    public void Hide(UIType uiType)
    {
        if (!activeUIs.ContainsKey(uiType))
            return;

        GameObject uiGO = activeUIs[uiType];
        if (uiGO != null)
        {
            uiGO.SetActive(false);

            // UIBase 肄쒕갚
            if (uiControllers.TryGetValue(uiType, out UIBase controller))
                controller.OnHide();

            DLog.Info($"[UIManager] {uiType} UI ?④?");
        }
    }

    // ?? UI ??젣 ????????????????????????????

    /// <summary>UI ??젣</summary>
    public void DestroyUI(UIType uiType)
    {
        if (!activeUIs.ContainsKey(uiType))
            return;

        GameObject uiGO = activeUIs[uiType];
        if (uiGO != null)
        {
            // UIBase 肄쒕갚
            if (uiControllers.TryGetValue(uiType, out UIBase controller))
                controller.OnDestroy();

            Destroy(uiGO);
            activeUIs.Remove(uiType);
            uiControllers.Remove(uiType);

            DLog.Info($"[UIManager] {uiType} UI ??젣");
        }
    }

    /// <summary>紐⑤뱺 UI ??젣</summary>
    public void DestroyAllUIs()
    {
        var keys = new List<UIType>(activeUIs.Keys);
        foreach (var uiType in keys)
        {
            DestroyUI(uiType);
        }
        DLog.Info("[UIManager] 紐⑤뱺 UI ??젣");
    }

    // ?? UI ?곹깭 議고쉶 ???????????????????????

    /// <summary>UI ?쒖꽦???곹깭</summary>
    public bool IsActive(UIType uiType)
    {
        if (activeUIs.TryGetValue(uiType, out GameObject uiGO))
            return uiGO != null && uiGO.activeSelf;
        return false;
    }

    /// <summary>UI 議댁옱 ?щ?</summary>
    public bool Exists(UIType uiType)
    {
        return activeUIs.ContainsKey(uiType) && activeUIs[uiType] != null;
    }

    /// <summary>UI 而⑦듃濡ㅻ윭 ?산린</summary>
    public T GetController<T>(UIType uiType) where T : UIBase
    {
        if (uiControllers.TryGetValue(uiType, out UIBase controller))
            return controller as T;
        return null;
    }
}

