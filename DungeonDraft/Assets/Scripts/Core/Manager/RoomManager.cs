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
public class RoomManager : MonoBehaviour
{
    [SerializeField] private MinionEntity minionPrefab;
    [SerializeField] private Vector3[] spawnPositions;

    private List<MinionEntity> minionList = new();
    private int currentRoomIndex = 0;

    private void Update()
    {
        CheckRoomClear();
    }

    // ── 방 시작 ────────────────────────────

    /// <summary>방 시작 - 미니언 스폰</summary>
    public void StartRoom()
    {
        if (minionPrefab == null)
        {
            Debug.LogWarning("[RoomManager] minionPrefab이 설정되지 않음");
            return;
        }

        if (spawnPositions == null || spawnPositions.Length == 0)
        {
            Debug.LogWarning("[RoomManager] spawnPositions이 설정되지 않음");
            return;
        }

        // 스폰 위치에서 미니언 생성
        foreach (var position in spawnPositions)
        {
            SpawnMinion(minionPrefab, position);
        }

        Debug.Log($"[RoomManager] 방 {currentRoomIndex} 시작 - {spawnPositions.Length}개 미니언 소환");
    }

    // ── 미니언 관리 ────────────────────────

    /// <summary>미니언 소환</summary>
    public void SpawnMinion(MinionEntity prefab, Vector3 position, Quaternion rotation = default)
    {
        var minion = Instantiate(prefab, position, rotation);
        RegisterMinion(minion);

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
            OnRoomClear();
        }
    }

    /// <summary>방 클리어 이벤트</summary>
    private void OnRoomClear()
    {
        Debug.Log($"[RoomManager] 방 {currentRoomIndex} 클리어");

        // 미니언 리스트 정리
        minionList.RemoveAll(m => m == null || m.CurrentHp <= 0);

        // GameManager에 알림
        GameManager.Instance.OnRoomClear();
    }

    // ── 상태 조회 ────────────────────────

    public int MinionCount => minionList.Count;
    public int CurrentRoomIndex => currentRoomIndex;
}
