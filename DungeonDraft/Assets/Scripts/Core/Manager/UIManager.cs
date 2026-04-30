using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// UI 관리 (모노싱글톤)
///
/// 역할:
/// - 게임 전체 UI 생성/숨김/삭제 관리
/// - 씬 전환 시에도 유지 (DontDestroyOnLoad)
/// - 설정창, 인벤토리 등 재사용 UI 관리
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

    // UI 프리팹 경로 (Resources 폴더 기준)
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

    // 생성된 UI 저장소
    private Dictionary<UIType, GameObject> activeUIs = new();
    private Dictionary<UIType, UIBase> uiControllers = new();

    // UI Canvas (부모)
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

        // EventSystem 찾기 (없으면 생성)
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();
            eventSystemGO.AddComponent<StandaloneInputModule>();
            Debug.Log("[UIManager] EventSystem 생성");
        }

        // Canvas 찾기 (없으면 생성)
        uiCanvas = FindFirstObjectByType<Canvas>();
        if (uiCanvas == null)
        {
            var canvasGO = new GameObject("UICanvas");
            canvasGO.transform.SetParent(transform);
            uiCanvas = canvasGO.AddComponent<Canvas>();
            uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<GraphicRaycaster>();
        }

        Debug.Log("[UIManager] 초기화 완료");
    }

    // ── UI 생성 ────────────────────────────

    /// <summary>UI 생성 (없으면 생성, 있으면 재사용)</summary>
    public void CreateUI(UIType uiType)
    {
        // 이미 생성되어 있으면 show만
        if (activeUIs.ContainsKey(uiType))
        {
            Show(uiType);
            return;
        }

        if (!uiPrefabPaths.ContainsKey(uiType))
        {
            Debug.LogError($"[UIManager] {uiType}의 프리팹 경로가 설정되지 않음");
            return;
        }

        string prefabPath = uiPrefabPaths[uiType];
        GameObject prefab = ResourceManager.Instance.Load<GameObject>(prefabPath);

        if (prefab == null)
        {
            Debug.LogError($"[UIManager] {prefabPath}를 찾을 수 없음");
            return;
        }

        // UI 생성
        GameObject uiInstance = Instantiate(prefab, uiCanvas.transform);
        activeUIs[uiType] = uiInstance;

        // UIBase 컨트롤러 찾기
        UIBase controller = uiInstance.GetComponent<UIBase>();
        if (controller != null)
            uiControllers[uiType] = controller;

        Debug.Log($"[UIManager] {uiType} UI 생성");
    }

    // ── UI 표시/숨김 ───────────────────────

    /// <summary>UI 표시</summary>
    public void Show(UIType uiType, UIBase.IUIData data = null)
    {
        // 없으면 먼저 생성
        if (!activeUIs.ContainsKey(uiType))
        {
            CreateUI(uiType);
        }

        GameObject uiGO = activeUIs.TryGetValue(uiType, out var go) ? go : null;
        if (uiGO != null)
        {
            uiGO.SetActive(true);

            // UIBase 콜백
            if (uiControllers.TryGetValue(uiType, out UIBase controller))
            {
                if (data != null)
                    controller.Init(data);
                else
                    controller.Init();
                controller.OnShow();
            }

            Debug.Log($"[UIManager] {uiType} UI 표시");
        }
    }

    /// <summary>UI 숨김</summary>
    public void Hide(UIType uiType)
    {
        if (!activeUIs.ContainsKey(uiType))
            return;

        GameObject uiGO = activeUIs[uiType];
        if (uiGO != null)
        {
            uiGO.SetActive(false);

            // UIBase 콜백
            if (uiControllers.TryGetValue(uiType, out UIBase controller))
                controller.OnHide();

            Debug.Log($"[UIManager] {uiType} UI 숨김");
        }
    }

    // ── UI 삭제 ────────────────────────────

    /// <summary>UI 삭제</summary>
    public void DestroyUI(UIType uiType)
    {
        if (!activeUIs.ContainsKey(uiType))
            return;

        GameObject uiGO = activeUIs[uiType];
        if (uiGO != null)
        {
            // UIBase 콜백
            if (uiControllers.TryGetValue(uiType, out UIBase controller))
                controller.OnDestroy();

            Destroy(uiGO);
            activeUIs.Remove(uiType);
            uiControllers.Remove(uiType);

            Debug.Log($"[UIManager] {uiType} UI 삭제");
        }
    }

    /// <summary>모든 UI 삭제</summary>
    public void DestroyAllUIs()
    {
        var keys = new List<UIType>(activeUIs.Keys);
        foreach (var uiType in keys)
        {
            DestroyUI(uiType);
        }
        Debug.Log("[UIManager] 모든 UI 삭제");
    }

    // ── UI 상태 조회 ───────────────────────

    /// <summary>UI 활성화 상태</summary>
    public bool IsActive(UIType uiType)
    {
        if (activeUIs.TryGetValue(uiType, out GameObject uiGO))
            return uiGO != null && uiGO.activeSelf;
        return false;
    }

    /// <summary>UI 존재 여부</summary>
    public bool Exists(UIType uiType)
    {
        return activeUIs.ContainsKey(uiType) && activeUIs[uiType] != null;
    }

    /// <summary>UI 컨트롤러 얻기</summary>
    public T GetController<T>(UIType uiType) where T : UIBase
    {
        if (uiControllers.TryGetValue(uiType, out UIBase controller))
            return controller as T;
        return null;
    }
}
