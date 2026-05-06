using UnityEngine;

/// <summary>
/// 개별 스테이지(라운드) 데이터
///
/// 역할:
/// - 각 스테이지의 적 리스트 정의 (스폰 순서, 스텟 배수 포함)
/// - 스테이지 타입 (일반/보스/엘리트) 지정
/// - 각 적마다 개별 난이도 스케일링
/// </summary>
[System.Serializable]
public class StageData
{
    [SerializeField] public int stageIndex;
    [SerializeField] public string stageName;
    [SerializeField] public StageType stageType = StageType.Normal;

    /// <summary>
    /// 스폰할 적들의 배열
    /// 배열 크기 = 스폰 위치 개수
    /// 각 EnemySpawn에는 적 이름과 스텟 배수가 포함됨
    /// </summary>
    [SerializeField] public EnemySpawn[] enemies = new EnemySpawn[0];

    public StageData()
    {
        stageIndex = 0;
        stageName = "Stage 0";
        stageType = StageType.Normal;
        enemies = new EnemySpawn[0];
    }

    public StageData(int index, string name, EnemySpawn[] enemySpawns, StageType type = StageType.Normal)
    {
        stageIndex = index;
        stageName = name;
        stageType = type;
        enemies = enemySpawns;
    }

    /// <summary>지정된 스폰 위치의 적 정보 반환</summary>
    public EnemySpawn GetEnemySpawn(int spawnIndex)
    {
        if (enemies == null || enemies.Length == 0)
        {
            DLog.Warning($"[StageData] Stage {stageIndex} enemies가 비어있음");
            return new EnemySpawn(0, 1.0f);
        }

        // 스폰 위치가 enemies 배열보다 많으면 순환
        int idx = spawnIndex % enemies.Length;
        return enemies[idx] ?? new EnemySpawn(0, 1.0f);
    }

    public int EnemyCount => enemies?.Length ?? 0;

    public override string ToString()
    {
        return $"[{stageIndex}] {stageName} ({stageType}) - {EnemyCount}개 적";
    }
}
