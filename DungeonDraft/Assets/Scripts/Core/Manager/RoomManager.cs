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
    private List<MinionEntity> minionList = new();
    private int currentRoomIndex = 0;
    private bool isRoomActive;
    private float difficultyMultiplier = 1.0f;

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
            DLog.Error($"[RoomManager] ✗ spawnPositions이 설정되지 않음 (null: {spawnPositions == null}, length: {spawnPositions?.Length ?? 0})");
            return;
        }

        if (enemyTable == null)
        {
            DLog.Error("[RoomManager] ✗ enemyTable을 로드할 수 없음");
            DLog.Error("[RoomManager] ResourceManager.Instance.Table.GetEnemyTable() = null");
            return;
        }

        DLog.Info($"[RoomManager] ✓ 모든 체크 통과 - {spawnPositions.Length}개 위치에서 미니언 스폰 시작");

        // 라운드별 적 종류 결정
        var enemyTypes = GetEnemyTypesForRoom(currentRoomIndex);

        // 스폰 위치에서 미니언 생성
        for (int i = 0; i < spawnPositions.Length; i++)
        {
            string enemyType = enemyTypes[i % enemyTypes.Count];
            SpawnMinionAsEnemy(enemyType, spawnPositions[i]);
        }

        isRoomActive = true;
        DLog.Info($"[RoomManager] ✓ 방 {currentRoomIndex} 시작 (난이도: {difficultyMultiplier:F2}x) - {spawnPositions.Length}개 미니언 소환 완료");
    }

    // ── 미니언 관리 ────────────────────────

    /// <summary>미니언 소환 (적 데이터 기반)</summary>
    public void SpawnMinionAsEnemy(string enemyName, Vector3 position, Quaternion rotation = default)
    {
        var enemyData = enemyTable.GetEnemy(enemyName);
        if (enemyData == null)
        {
            DLog.Error($"[RoomManager] {enemyName} 데이터를 찾을 수 없음");
            return;
        }

        SpawnMinion(enemyName, position, rotation, enemyData);
    }

    /// <summary>미니언 소환 (풀에서 꺼냄)</summary>
    public void SpawnMinion(string enemyName, Vector3 position, Quaternion rotation = default, Enemy enemyData = null)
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

        // 난이도 스케일링 적용
        ApplyDifficultyToMinion(minion);

        minion.onDeath += () => UnregisterMinion(minion);

        onMinionSpawned?.Invoke(minion);

        DLog.Info($"[RoomManager] 미니언 소환: {minion.name} ({enemyName}) (난이도: {difficultyMultiplier:F2}x)");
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

    /// <summary>라운드별 난이도 곱셈값 계산</summary>
    private void CalculateDifficultyForNextRound()
    {
        difficultyMultiplier = 1.0f + (currentRoomIndex * 0.1f);
        DLog.Info($"[RoomManager] 라운드 {currentRoomIndex} 난이도 설정: {difficultyMultiplier:F2}x");
    }

    /// <summary>미니언에 난이도 적용 (체력 및 공격력 증가)</summary>
    private void ApplyDifficultyToMinion(MinionEntity minion)
    {
        if (minion == null) return;

        minion.StatSystem.SetBaseStat(StatType.MaxHp, minion.MaxHp * difficultyMultiplier);
        minion.StatSystem.SetBaseStat(StatType.Attack, minion.Attack * difficultyMultiplier);
    }

    /// <summary>라운드별 적 종류 결정</summary>
    private List<string> GetEnemyTypesForRoom(int roomIndex)
    {
        var enemies = new List<string>();

        if (roomIndex == 0)
        {
            enemies.Add("Goblin");
        }
        else if (roomIndex == 1)
        {
            enemies.Add("Goblin");
            enemies.Add("Orc");
        }
        else if (roomIndex == 2)
        {
            enemies.Add("Orc");
            enemies.Add("Troll");
        }
        else
        {
            enemies.Add("Troll");
            enemies.Add("Boss");
        }

        return enemies;
    }
}
