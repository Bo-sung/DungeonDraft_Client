using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 적 테이블 (Goblin, Orc, Troll, Boss 등)
///
/// 역할:
/// - int ID 또는 이름으로 Enemy 데이터 검색 (Dictionary 캐시로 O(1))
/// - RoomManager에서 사용
/// </summary>
[CreateAssetMenu(fileName = "EnemyTable", menuName = "DungeonDraft/Enemy/EnemyTable")]
public class EnemyTable : ScriptableObject
{
    [SerializeField] private Enemy[] enemies;

    private Dictionary<int, Enemy> _idCache;

    private void OnEnable() => BuildCache();

    private void BuildCache()
    {
        _idCache = new();
        if (enemies == null) return;

        foreach (var enemy in enemies)
        {
            if (enemy == null) continue;
            if (_idCache.ContainsKey(enemy.enemyId))
            {
                DLog.Warning($"[EnemyTable] 중복 ID: {enemy.enemyId} ({enemy.enemyName})");
                continue;
            }
            _idCache[enemy.enemyId] = enemy;
        }

        DLog.Info($"[EnemyTable] 캐시 구축: {_idCache.Count}개");
    }

    /// <summary>int ID 기반 O(1) 조회</summary>
    public Enemy GetEnemy(int enemyId)
    {
        if (_idCache == null) BuildCache();
        if (_idCache.TryGetValue(enemyId, out var enemy)) return enemy;

        DLog.Warning($"[EnemyTable] ID {enemyId}를 찾을 수 없음");
        return null;
    }

    /// <summary>string 이름 기반 조회 (Deprecated)</summary>
    [System.Obsolete("GetEnemy(int)를 사용하세요.")]
    public Enemy GetEnemy(string enemyName)
    {
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.enemyName == enemyName)
                return enemy;
        }

        DLog.Warning($"[EnemyTable] {enemyName}을 찾을 수 없음");
        return null;
    }

    public Enemy[] GetAllEnemies() => enemies;
    public void SetEnemies(Enemy[] newEnemies)
    {
        enemies = newEnemies;
        BuildCache();
    }
}
