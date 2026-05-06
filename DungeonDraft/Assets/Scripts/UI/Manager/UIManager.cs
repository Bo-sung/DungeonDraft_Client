using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// UI 관리자 (모든 UI 생성/표시/제거 담당)
///
/// 역할:
/// - 게임 전체 UI 생성/표시/제거 관리
/// - 싱글톤 구조 (DontDestroyOnLoad)
/// - 설정값 인스펙터 노출 (프리펩 경로 관리)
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

    private readonly Dictionary<UIType, string> uiPrefabPaths = new()
    {
        { UIType.MainMenu, "Prefabs/UI/Screen/UITitle" },
        { UIType.Settings, "Prefabs/UI/Screen/UISettings" },
        { UIType.Inventory, "Prefabs/UI/Screen/UIInventory" },
        { UIType.Pause, "Prefabs/UI/Screen/UIPause" },
        { UIType.WeaponSelect, "Prefabs/UI/UIWeaponSelect" }, // 현재 UI/ 폴더에 있음
        { UIType.RewardSelect, "Prefabs/UI/Screen/UIRewardSelect" },
        { UIType.GameOver, "Prefabs/UI/Screen/UIGameOver" },
        { UIType.HUD, "Prefabs/UI/Screen/UIHUD" }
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
            DontDestroyOnLoad(eventSystemGO);
            DLog.Info("[UIManager] EventSystem 생성 및 DontDestroyOnLoad 적용");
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

        DLog.Info("[UIManager] 초기화 완료");
    }

    // UI 생성 및 관리

    /// <summary>UI 생성 (없으면 생성, 있으면 표시)</summary>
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
            DLog.Error($"[UIManager] {uiType}의 프리펩 경로가 설정되지 않음");
            return;
        }

        string prefabPath = uiPrefabPaths[uiType];
        GameObject prefab = ResourceManager.Instance.Load<GameObject>(prefabPath);

        if (prefab == null)
        {
            DLog.Error($"[UIManager] {prefabPath}를 찾을 수 없음");
            return;
        }

        // UI 생성
        GameObject uiInstance = Instantiate(prefab, uiCanvas.transform);
        activeUIs[uiType] = uiInstance;

        // UIBase 컨트롤러 찾기
        UIBase controller = uiInstance.GetComponent<UIBase>();
        if (controller != null)
            uiControllers[uiType] = controller;

        DLog.Info($"[UIManager] {uiType} UI 생성");
    }

    // UI 표시/제거 메서드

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

            DLog.Info($"[UIManager] {uiType} UI 표시");
        }
    }

    /// <summary>UI 제거</summary>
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

            DLog.Info($"[UIManager] {uiType} UI 제거");
        }
    }

    // UI 제거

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

            DLog.Info($"[UIManager] {uiType} UI 삭제");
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
        DLog.Info("[UIManager] 모든 UI 삭제");
    }

    // UI 상태 조회

    /// <summary>UI 표시 여부</summary>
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

    /// <summary>UI 컨트롤러 획득</summary>
    public T GetController<T>(UIType uiType) where T : UIBase
    {
        if (uiControllers.TryGetValue(uiType, out UIBase controller))
            return controller as T;
        return null;
    }
}
