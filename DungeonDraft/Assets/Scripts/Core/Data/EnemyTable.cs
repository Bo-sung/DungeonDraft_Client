using UnityEngine;

/// <summary>
/// 적 테이블 (Goblin, Orc, Troll, Boss 등)
///
/// 역할:
/// - 적 이름으로 Enemy 데이터 검색
/// - RoomManager에서 사용
/// </summary>
[CreateAssetMenu(fileName = "EnemyTable", menuName = "DungeonDraft/Enemy/EnemyTable")]
public class EnemyTable : ScriptableObject
{
    [SerializeField] private Enemy[] enemies;

    public Enemy GetEnemy(string enemyName)
    {
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.enemyName == enemyName)
                return enemy;
        }

        Debug.LogWarning($"[EnemyTable] {enemyName}을 찾을 수 없음");
        return null;
    }

    public Enemy[] GetAllEnemies() => enemies;
    public void SetEnemies(Enemy[] newEnemies) => enemies = newEnemies;
}
