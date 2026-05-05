using System.Collections.Generic;
using UnityEngine;

public class MinionEntityPool : MonoBehaviour
{
    private Dictionary<string, Queue<MinionEntity>> availablePool = new();
    private Dictionary<string, List<MinionEntity>> activePool = new();
    private Dictionary<string, MinionEntity> prefabByType = new();

    public void RegisterType(string enemyName, MinionEntity prefab, int initialSize = 3)
    {
        if (prefab == null)
        {
            DLog.Warning($"[MinionEntityPool] {enemyName} 프리펩이 null - 등록 건너뜀");
            return;
        }

        prefabByType[enemyName] = prefab;
        availablePool[enemyName] = new Queue<MinionEntity>();
        activePool[enemyName] = new List<MinionEntity>();

        for (int i = 0; i < initialSize; i++)
            CreateInstance(enemyName, prefab);

        DLog.Info($"[MinionEntityPool] {enemyName} 풀 예열: {initialSize}개");
    }

    public MinionEntity Get(string enemyName, Vector3 position, Quaternion rotation)
    {
        if (!availablePool.TryGetValue(enemyName, out var queue))
        {
            DLog.Error($"[MinionEntityPool] 등록되지 않은 타입: {enemyName}");
            return null;
        }

        MinionEntity minion;
        if (queue.Count > 0)
        {
            minion = queue.Dequeue();
        }
        else
        {
            if (!prefabByType.TryGetValue(enemyName, out var prefab))
            {
                DLog.Error($"[MinionEntityPool] 동적 생성 실패 - 프리펩 없음: {enemyName}");
                return null;
            }
            minion = CreateInstance(enemyName, prefab);
        }

        minion.transform.SetPositionAndRotation(position, rotation);
        minion.gameObject.SetActive(true);
        activePool[enemyName].Add(minion);

        return minion;
    }

    public void Return(MinionEntity minion)
    {
        if (minion == null)
        {
            DLog.Warning("[MinionEntityPool] null 미니언 반환 시도");
            return;
        }

        string type = minion.EnemyType;
        if (type == null || !activePool.ContainsKey(type))
        {
            DLog.Warning($"[MinionEntityPool] 알 수 없는 타입 반환: {type}");
            return;
        }

        minion.ResetForPool();
        minion.gameObject.SetActive(false);
        activePool[type].Remove(minion);
        availablePool[type].Enqueue(minion);

        DLog.Info($"[MinionEntityPool] {type} 반환 완료 (대기: {availablePool[type].Count})");
    }

    private MinionEntity CreateInstance(string enemyName, MinionEntity prefab)
    {
        var instance = Instantiate(prefab, transform);
        instance.gameObject.SetActive(false);
        availablePool[enemyName].Enqueue(instance);
        return instance;
    }

    public void LogPoolStatus()
    {
        foreach (var key in availablePool.Keys)
            DLog.Info($"[MinionEntityPool] {key}: 대기={availablePool[key].Count} 활성={activePool[key].Count}");
    }

    public int AvailableCount(string enemyName)
        => availablePool.TryGetValue(enemyName, out var q) ? q.Count : 0;

    public int ActiveCount(string enemyName)
        => activePool.TryGetValue(enemyName, out var l) ? l.Count : 0;
}
