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
    [SerializeField] private MinionEntity minionPrefab;
    [SerializeField] private Vector3[] spawnPositions;

    private EnemyTable enemyTable;
    private List<MinionEntity> minionList = new();
    private int currentRoomIndex = 0;
    private bool isRoomActive;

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
            Debug.LogError("[RoomManager] EnemyTable을 로드할 수 없음");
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
        Debug.Log("[RoomManager] StartRoom() 호출됨");

        if (minionPrefab == null)
        {
            Debug.LogError("[RoomManager] ✗ minionPrefab이 설정되지 않음");
            return;
        }

        if (spawnPositions == null || spawnPositions.Length == 0)
        {
            Debug.LogError($"[RoomManager] ✗ spawnPositions이 설정되지 않음 (null: {spawnPositions == null}, length: {spawnPositions?.Length ?? 0})");
            return;
        }

        if (enemyTable == null)
        {
            Debug.LogError("[RoomManager] ✗ enemyTable을 로드할 수 없음");
            Debug.LogError("[RoomManager] ResourceManager.Instance.Table.GetEnemyTable() = null");
            return;
        }

        Debug.Log($"[RoomManager] ✓ 모든 체크 통과 - {spawnPositions.Length}개 위치에서 미니언 스폰 시작");

        // 스폰 위치에서 미니언 생성 (Goblin으로 고정)
        foreach (var position in spawnPositions)
        {
            SpawnMinionAsEnemy("Goblin", position);
        }

        isRoomActive = true;
        Debug.Log($"[RoomManager] ✓ 방 {currentRoomIndex} 시작 - {spawnPositions.Length}개 미니언 소환 완료");
    }

    // ── 미니언 관리 ────────────────────────

    /// <summary>미니언 소환 (적 데이터 기반)</summary>
    public void SpawnMinionAsEnemy(string enemyName, Vector3 position, Quaternion rotation = default)
    {
        var enemyData = enemyTable.GetEnemy(enemyName);
        if (enemyData == null)
        {
            Debug.LogError($"[RoomManager] {enemyName} 데이터를 찾을 수 없음");
            return;
        }

        SpawnMinion(minionPrefab, position, rotation, enemyData);
    }

    /// <summary>미니언 소환</summary>
    public void SpawnMinion(MinionEntity prefab, Vector3 position, Quaternion rotation = default, Enemy enemyData = null)
    {
        var minion = Instantiate(prefab, position, rotation);
        RegisterMinion(minion);

        // 적 데이터 초기화
        if (enemyData != null)
        {
            minion.InitializeAsEnemy(enemyData);
        }

        // 사망 이벤트 콜백 등록
        minion.onDeath += () => UnregisterMinion(minion);

        Debug.Log($"[RoomManager] 미니언 소환: {minion.name}");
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
        Debug.Log($"[RoomManager] 미니언 제거: {minion.name}");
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
        Debug.Log($"[RoomManager] 방 {currentRoomIndex} 클리어");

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
        // 다음 방 시작 (현재 미구현)
        // StartRoom();
    }
}
