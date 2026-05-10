using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 리소스 중앙 관리 (순수 C# 싱글톤)
///
/// 역할:
/// - Resources.Load 호출 통합
/// - 로드된 리소스 캐싱
/// - 중복 로드 방지
/// </summary>
public class ResourceManager
{
    private static ResourceManager instance;
    public static ResourceManager Instance => instance ??= new ResourceManager();

    private Dictionary<string, object> cache = new Dictionary<string, object>();
    private TableManager tableManager;

    public TableManager Table => tableManager;

    private ResourceManager()
    {
        DLog.Info("[ResourceManager] 싱글톤 인스턴스 생성");
        tableManager = new TableManager();
    }

    /// <summary>초기화 (하위 매니저들 초기화)</summary>
    public void Initialize()
    {
        DLog.Info("[ResourceManager] 초기화 중...");
        tableManager.Initialize();
        DLog.Info("[ResourceManager] 초기화 완료");
    }

    /// <summary>리소스 로드 (캐싱)</summary>
    public T Load<T>(string path) where T : Object
    {
        if (cache.TryGetValue(path, out var cached))
        {
            DLog.Verbose($"[ResourceManager] 캐시에서 로드: {path}");
            return cached as T;
        }

        var resource = Resources.Load<T>(path);
        if (resource != null)
        {
            cache[path] = resource;
            DLog.Verbose($"[ResourceManager] 새로 로드: {path}");
        }
        else
        {
            DLog.Error($"[ResourceManager] 로드 실패: {path}");
        }

        return resource;
    }


    // ── 무기 ────

    public WeaponBase LoadWeapon(string prefabName) => Load<WeaponBase>(GameConstants.GetWeaponPath(prefabName));

    // ── 미니언 ────

    public MinionEntity LoadMinion(string enemyName) => Load<MinionEntity>(GameConstants.GetMinionPath(enemyName));

    // ── UI ────

    public GameObject LoadUIPanel(UIManager.UIType uiType)
    {
        string path = $"Prefabs/UI/{uiType}";
        return Load<GameObject>(path);
    }

    // ── 발사체 ────

    public GameObject LoadProjectile(string projectileName)
    {
        return Load<GameObject>(GameConstants.GetProjectilePath(projectileName));
    }

    // ── 이펙트 ────

    public GameObject LoadEffect(string effectName)
    {
        return Load<GameObject>(GameConstants.GetEffectPath(effectName));
    }
}
