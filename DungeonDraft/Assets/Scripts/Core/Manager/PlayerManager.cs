using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 플레이어 관리
///
/// 역할:
/// - 플레이어 스폰
/// - 플레이어 정보 조회/관리
/// - 플레이어 등록/해제
/// </summary>
public class PlayerManager : BaseSubGameManager
{
    [SerializeField] private PlayerEntity playerPrefab;
    [SerializeField] private Vector3 spawnPosition = Vector3.zero;

    private PlayerEntity player;
    private List<PlayerEntity> allPlayers = new();

    protected override void Awake()
    {
        base.Awake();
        // 씬에 이미 있는 플레이어 찾기
        player = FindFirstObjectByType<PlayerEntity>();
        if (player != null)
        {
            RegisterPlayer(player);
        }
    }

    // ── 플레이어 스폰 ─────────────────────

    /// <summary>플레이어 스폰</summary>
    public PlayerEntity SpawnPlayer()
    {
        if (player != null)
        {
            Debug.LogWarning("[PlayerManager] 플레이어가 이미 존재함");
            return player;
        }

        if (playerPrefab == null)
        {
            Debug.LogError("[PlayerManager] playerPrefab이 설정되지 않음");
            return null;
        }

        player = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
        RegisterPlayer(player);

        Debug.Log("[PlayerManager] 플레이어 스폰");
        return player;
    }

    // ── 플레이어 관리 ─────────────────────

    /// <summary>플레이어 등록</summary>
    public void RegisterPlayer(PlayerEntity playerEntity)
    {
        if (playerEntity == null) return;

        if (!allPlayers.Contains(playerEntity))
            allPlayers.Add(playerEntity);
    }

    /// <summary>플레이어 해제 (사망 시)</summary>
    public void UnregisterPlayer(PlayerEntity playerEntity)
    {
        allPlayers.Remove(playerEntity);
        if (player == playerEntity)
            player = null;
    }

    // ── 플레이어 조회 ─────────────────────

    /// <summary>현재 플레이어 반환</summary>
    public PlayerEntity GetPlayer() => player;

    /// <summary>가장 가까운 플레이어 반환</summary>
    public PlayerEntity GetNearestPlayer(Vector3 position)
    {
        // 파괴된 플레이어 제거
        allPlayers.RemoveAll(p => p == null);

        if (allPlayers.Count == 0) return null;
        if (allPlayers.Count == 1) return allPlayers[0];

        PlayerEntity nearest = allPlayers[0];
        float minDistance = Vector3.Distance(position, nearest.transform.position);

        for (int i = 1; i < allPlayers.Count; i++)
        {
            if (allPlayers[i] == null) continue;
            float distance = Vector3.Distance(position, allPlayers[i].transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = allPlayers[i];
            }
        }

        return nearest;
    }

    /// <summary>모든 플레이어 반환</summary>
    public PlayerEntity[] GetAllPlayers() => allPlayers.ToArray();

    /// <summary>플레이어 수</summary>
    public int PlayerCount => allPlayers.Count;
}
