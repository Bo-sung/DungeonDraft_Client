using UnityEngine;

/// <summary>
/// 스테이지 테이블 (모든 스테이지 데이터 관리)
///
/// 역할:
/// - 스테이지 인덱스로 StageData 검색
/// - GameDataGenerator에서 자동 생성
/// - RoomManager에서 참조
/// </summary>
[CreateAssetMenu(fileName = "StageTable", menuName = "DungeonDraft/Stage/StageTable")]
public class StageTable : ScriptableObject
{
    [SerializeField] private StageData[] stages;

    public StageData GetStage(int stageIndex)
    {
        if (stages == null || stageIndex < 0 || stageIndex >= stages.Length)
        {
            DLog.Warning($"[StageTable] 스테이지 {stageIndex}를 찾을 수 없음 (전체: {stages?.Length ?? 0})");
            return GetDefaultStage(stageIndex);
        }

        if (stages[stageIndex] == null)
        {
            DLog.Warning($"[StageTable] 스테이지 {stageIndex}가 null");
            return GetDefaultStage(stageIndex);
        }

        return stages[stageIndex];
    }

    public int StageCount => stages?.Length ?? 0;

    public StageData[] GetAllStages() => stages;

    public void SetStages(StageData[] newStages) => stages = newStages;

    /// <summary>스테이지가 없을 때 기본값 반환</summary>
    private StageData GetDefaultStage(int stageIndex)
    {
        return new StageData
        {
            stageIndex = stageIndex,
            stageName = $"Stage {stageIndex}",
            stageType = StageType.Normal,
            enemies = new EnemySpawn[0]
        };
    }
}
