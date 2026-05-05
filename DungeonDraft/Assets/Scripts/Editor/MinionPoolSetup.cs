using UnityEditor;
using UnityEngine;

public class MinionPoolSetup
{
    [MenuItem("DungeonDraft/Setup/Assign Minion Prefabs to EnemyTable")]
    public static void AssignMinionPrefabsToEnemyTable()
    {
        var enemyTablePath = "Assets/Resources/GameData/Enemies/EnemyTable.asset";
        var enemyTable = AssetDatabase.LoadAssetAtPath<EnemyTable>(enemyTablePath);

        if (enemyTable == null)
        {
            Debug.LogError("[MinionPoolSetup] EnemyTable을 찾을 수 없음: " + enemyTablePath);
            return;
        }

        var minionPrefabPath = "Assets/Resources/Prefabs/Characters/Minion.prefab";
        var minionPrefab = AssetDatabase.LoadAssetAtPath<MinionEntity>(minionPrefabPath);

        if (minionPrefab == null)
        {
            Debug.LogError("[MinionPoolSetup] Minion.prefab을 찾을 수 없음: " + minionPrefabPath);
            return;
        }

        var enemies = enemyTable.GetAllEnemies();
        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogWarning("[MinionPoolSetup] EnemyTable이 비어있음");
            return;
        }

        int assignedCount = 0;
        foreach (var enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.minionPrefab = minionPrefab;
                assignedCount++;
            }
        }

        EditorUtility.SetDirty(enemyTable);
        AssetDatabase.SaveAssets();

        Debug.Log($"[MinionPoolSetup] ✓ {assignedCount}개 적에 Minion.prefab 할당 완료");
    }
}
