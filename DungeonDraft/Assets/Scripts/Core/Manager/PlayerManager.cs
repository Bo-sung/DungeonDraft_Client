using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : BaseSubGameManager
{
    [SerializeField] private PlayerEntity playerPrefab;
    [SerializeField] private Vector3 spawnPosition = Vector3.zero;

    private PlayerEntity player;
    private List<PlayerEntity> allPlayers = new();

    protected override void Awake()
    {
        base.Awake();
        player = FindFirstObjectByType<PlayerEntity>();
        if (player != null)
            RegisterPlayer(player);
    }

    public PlayerEntity SpawnPlayer()
    {
        if (player != null)
        {
            DLog.Warning("[PlayerManager] 플레이어가 이미 존재함");
            return player;
        }

        if (playerPrefab == null)
        {
            DLog.Error("[PlayerManager] playerPrefab이 설정되지 않음");
            return null;
        }

        player = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
        RegisterPlayer(player);
        DLog.Info("[PlayerManager] 플레이어 스폰");
        return player;
    }

    public void RegisterPlayer(PlayerEntity playerEntity)
    {
        if (playerEntity == null) return;
        if (!allPlayers.Contains(playerEntity))
            allPlayers.Add(playerEntity);
    }

    public void UnregisterPlayer(PlayerEntity playerEntity)
    {
        allPlayers.Remove(playerEntity);
        if (player == playerEntity)
            player = null;
    }

    public PlayerEntity GetPlayer() => player;

    public PlayerEntity GetNearestPlayer(Vector3 position)
    {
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

    public PlayerEntity[] GetAllPlayers() => allPlayers.ToArray();
    public int PlayerCount => allPlayers.Count;

    public override void OnGameStart()
    {
        if (player != null)
            player.onDeath += OnPlayerDeath;
    }

    private void OnPlayerDeath()
    {
        DLog.Info("[PlayerManager] 플레이어 사망");
        GameFlowManager.Instance.OnGamePlayerDead();
    }
}
