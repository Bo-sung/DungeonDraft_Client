using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 방(라운드) 관리
///
/// 역할:
/// - 현재 방의 몬스터 추적
/// - 모든 몬스터 사망 → 클리어 판정
/// - GameManager에 이벤트 전달
/// </summary>
public class RoomManager : BaseSubGameManager
{
    [SerializeField] private Vector3[] spawnPositions;

    public event System.Action<MinionEntity> onMinionSpawned;
    public event System.Action<MinionEntity> onMinionDespawned;

    private EnemyTable enemyTable;
    private StageTable stageTable;
    private List<MinionEntity> minionList = new();
    private int currentRoomIndex = 0;
    private bool isRoomActive;
    private StageData currentStageData;

    protected override void Awake()
    {
        base.Awake();
        // ResourceManager 접근 금지 - OnInitialize에서 처리
    }

    protected override void OnInitialize()
    {
        enemyTable = ResourceManager.Instance.Table.GetEnemyTable();
        if (enemyTable == null)
        {
            DLog.Error("[RoomManager] EnemyTable을 로드할 수 없음");
        }

        stageTable = ResourceManager.Instance.Table.GetStageTable();
        if (stageTable == null)
        {
            DLog.Error("[RoomManager] StageTable을 로드할 수 없음");
        }
    }

    private void Update()
    {
        if (!isRoomActive) return;
        CheckRoomClear();
    }

    // ── 방 시작 ────────────────────────────

    /// <summary>방 시작 - 미니언 스폰</summary>
    public void StartRoom()
    {
        DLog.Info("[RoomManager] StartRoom() 호출됨");

        if (spawnPositions == null || spawnPositions.Length == 0)
        {
            DLog.Error($"[RoomManager] ✗ spawnPositions이 설정되지 않음");
            return;
        }

        if (enemyTable == null)
        {
            DLog.Error("[RoomManager] ✗ enemyTable을 로드할 수 없음");
            return;
        }

        if (stageTable == null)
        {
            DLog.Error("[RoomManager] ✗ stageTable을 로드할 수 없음");
            return;
        }

        // 스테이지 데이터 로드
        currentStageData = stageTable.GetStage(currentRoomIndex);
        if (currentStageData == null)
        {
            DLog.Error($"[RoomManager] ✗ 스테이지 {currentRoomIndex} 데이터를 찾을 수 없음");
            return;
        }

        DLog.Info($"[RoomManager] ✓ 스테이지 데이터 로드: {currentStageData.stageName} ({currentStageData.stageType})");

        // 스폰 위치에서 미니언 생성
        for (int i = 0; i < spawnPositions.Length; i++)
        {
            var enemySpawn = currentStageData.GetEnemySpawn(i);
            SpawnMinionAsEnemy(enemySpawn.enemyId, spawnPositions[i], enemySpawn.statMultiplier);
        }

        isRoomActive = true;
        DLog.Info($"[RoomManager] ✓ 방 {currentRoomIndex} 시작 - {spawnPositions.Length}개 미니언 소환 완료");
    }

    // ── 미니언 관리 ────────────────────────

    /// <summary>미니언 소환 (int ID 기반)</summary>
    public void SpawnMinionAsEnemy(int enemyId, Vector3 position, float statMultiplier = 1.0f, Quaternion rotation = default)
    {
        var enemyData = enemyTable.GetEnemy(enemyId);
        if (enemyData == null)
        {
            DLog.Error($"[RoomManager] ID {enemyId} 데이터를 찾을 수 없음");
            return;
        }

        SpawnMinion(enemyData.enemyName, position, rotation, enemyData, statMultiplier);
    }

    /// <summary>미니언 소환 (string 이름 기반 - Deprecated)</summary>
    [System.Obsolete("SpawnMinionAsEnemy(int)를 사용하세요.")]
    public void SpawnMinionAsEnemy(string enemyName, Vector3 position, float statMultiplier = 1.0f, Quaternion rotation = default)
    {
        var enemyData = enemyTable.GetEnemy(enemyName);
        if (enemyData == null)
        {
            DLog.Error($"[RoomManager] {enemyName} 데이터를 찾을 수 없음");
            return;
        }

        SpawnMinion(enemyName, position, rotation, enemyData, statMultiplier);
    }

    /// <summary>미니언 소환 (풀에서 꺼냄)</summary>
    public void SpawnMinion(string enemyName, Vector3 position, Quaternion rotation = default, Enemy enemyData = null, float statMultiplier = 1.0f)
    {
        var minion = PoolManager.Minion?.Get(enemyName, position, rotation);
        if (minion == null)
        {
            DLog.Error($"[RoomManager] 풀에서 미니언 꺼내기 실패: {enemyName}");
            return;
        }

        RegisterMinion(minion);

        if (enemyData != null)
            minion.InitializeAsEnemy(enemyData);

        // 개별 스텟 배수 적용
        ApplyStatMultiplierToMinion(minion, statMultiplier);

        minion.onDeath += () => UnregisterMinion(minion);

        onMinionSpawned?.Invoke(minion);

        DLog.Info($"[RoomManager] 미니언 소환: {minion.name} ({enemyName}) (배수: {statMultiplier:F2}x)");
    }

    /// <summary>미니언 등록</summary>
    public void RegisterMinion(MinionEntity minion)
    {
        if (minion != null && !minionList.Contains(minion))
            minionList.Add(minion);
    }

    /// <summary>미니언 제거 (사망 시 호출)</summary>
    public void UnregisterMinion(MinionEntity minion)
    {
        minionList.Remove(minion);

        onMinionDespawned?.Invoke(minion);

        PoolManager.Minion?.Return(minion);

        DLog.Info($"[RoomManager] 미니언 제거: {minion.name}");

        if (isRoomActive && minionList.Count == 0)
            OnRoomClearInternal();
    }

    // ── 클리어 판정 ────────────────────────

    /// <summary>방 클리어 판정</summary>
    private void CheckRoomClear()
    {
        if (minionList.Count == 0)
            return;

        // 살아있는 미니언 확인
        bool allDead = true;
        foreach (var minion in minionList)
        {
            if (minion != null && minion.CurrentHp > 0)
            {
                allDead = false;
                break;
            }
        }

        if (allDead)
        {
            OnRoomClearInternal();
        }
    }

    /// <summary>방 클리어 내부 처리</summary>
    private void OnRoomClearInternal()
    {
        isRoomActive = false;
        DLog.Info($"[RoomManager] 방 {currentRoomIndex} 클리어");

        // 미니언 리스트 정리
        minionList.RemoveAll(m => m == null || m.CurrentHp <= 0);

        // GameManager에 알림
        GameManager.NotifyRoomClear();
    }

    // ── 상태 조회 ────────────────────────

    public int MinionCount => minionList.Count;
    public int CurrentRoomIndex => currentRoomIndex;

    // ── 게임 상태 훅 ────────────────────

    public override void OnGameStart()
    {
        StartRoom();
    }

    public override void OnRoomClear()
    {
        currentRoomIndex++;
    }

    public override void OnNextRound()
    {
        // 난이도 계산 후 다음 방 시작
        CalculateDifficultyForNextRound();
        StartRoom();
    }

    // ── 난이도 스케일링 ────────────────────

    /// <summary>라운드별 난이도 곱셈값 계산 (StageData에서 읽음)</summary>
    private void CalculateDifficultyForNextRound()
    {
        // 난이도는 이제 StageTable에서 읽음
        // 이 메서드는 호환성 유지용 (호출 시 StartRoom에서 로드됨)
        DLog.Info($"[RoomManager] 다음 라운드 준비: {currentRoomIndex}");
    }

    /// <summary>미니언에 스텟 배수 적용 (개별 난이도 조정)</summary>
    private void ApplyStatMultiplierToMinion(MinionEntity minion, float statMultiplier)
    {
        if (minion == null) return;

        minion.StatSystem.SetBaseStat(StatType.MaxHp, minion.MaxHp * statMultiplier);
        minion.StatSystem.SetBaseStat(StatType.Attack, minion.Attack * statMultiplier);
        minion.StatSystem.SetBaseStat(StatType.Defense, minion.Defense * statMultiplier);
    }

}
