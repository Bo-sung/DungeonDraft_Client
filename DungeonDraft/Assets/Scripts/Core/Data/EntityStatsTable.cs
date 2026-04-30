using UnityEngine;

/// <summary>
/// 엔티티 스탯 테이블 (Player, Goblin, Orc, Troll, Boss 등)
/// </summary>
[CreateAssetMenu(fileName = "EntityStatsTable", menuName = "DungeonDraft/EntityStatsTable")]
public class EntityStatsTable : ScriptableObject
{
    [SerializeField] private EntityStatData[] entities;

    public EntityStatData GetEntityStats(string entityName)
    {
        foreach (var entity in entities)
        {
            if (entity != null && entity.name == entityName)
                return entity;
        }

        Debug.LogWarning($"[EntityStatsTable] {entityName}을 찾을 수 없음");
        return null;
    }

    public EntityStatData[] GetAllEntities() => entities;
    public void SetEntities(EntityStatData[] newEntities) => entities = newEntities;
}
