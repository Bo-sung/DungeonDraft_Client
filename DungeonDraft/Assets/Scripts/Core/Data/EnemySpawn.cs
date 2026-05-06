using UnityEngine;

/// <summary>
/// 스테이지의 개별 적 스폰 정보
///
/// 역할:
/// - 적 ID와 스텟 배수를 함께 정의
/// - 각 적마다 다른 난이도 지정 가능
/// </summary>
[System.Serializable]
public class EnemySpawn
{
    [SerializeField] public int enemyId;
    [SerializeField] public float statMultiplier = 1.0f;

    public EnemySpawn()
    {
        enemyId = 0;
        statMultiplier = 1.0f;
    }

    public EnemySpawn(int id, float multiplier)
    {
        enemyId = id;
        statMultiplier = multiplier;
    }

    public override string ToString()
    {
        return $"EnemyId:{enemyId} ({statMultiplier:F1}x)";
    }
}
