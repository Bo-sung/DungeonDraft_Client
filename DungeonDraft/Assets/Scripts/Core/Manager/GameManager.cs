using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 게임 상태 및 라운드 관리 (싱글톤)
///
/// 역할:
/// - 게임 상태 (Ready / Playing / Reward / GameOver)
/// - 무기 선택 → 플레이어 초기화
/// - 방 클리어 → 보상 연동
/// - 플레이어 사망 → GameOver
/// </summary>
public class GameManager : MonoBehaviour
{
    public enum GameState { Ready, Playing, Reward, GameOver }

    private static GameManager instance;
    public static GameManager Instance => instance;

    private GameState currentState = GameState.Ready;
    private PlayerManager playerManager;
    private RewardSystem rewardSystem;
    private RoomManager roomManager;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        playerManager = GetComponent<PlayerManager>();
        rewardSystem = GetComponent<RewardSystem>();
        roomManager = GetComponent<RoomManager>();
    }

    // ── 게임 시작 ──────────────────────────

    /// <summary>무기 선택 후 게임 시작</summary>
    public void StartGame(WeaponBase weapon)
    {
        if (playerManager == null)
        {
            Debug.LogError("[GameManager] PlayerManager를 찾을 수 없음");
            return;
        }

        // 플레이어 스폰 (또는 기존 플레이어 조회)
        var player = playerManager.GetPlayer();
        if (player == null)
        {
            player = playerManager.SpawnPlayer();
        }

        if (player == null)
        {
            Debug.LogError("[GameManager] 플레이어 생성 실패");
            return;
        }

        // 무기 장착
        player.EquipWeapon(weapon);

        currentState = GameState.Playing;
        Debug.Log("[GameManager] 게임 시작");

        // 방 시작 - 미니언 스폰
        if (roomManager != null)
            roomManager.StartRoom();
    }

    // ── 상태 전환 ──────────────────────────

    /// <summary>방 클리어 → 보상 상태</summary>
    public void OnRoomClear()
    {
        if (currentState != GameState.Playing) return;

        currentState = GameState.Reward;
        Debug.Log("[GameManager] 방 클리어 → 보상 단계");

        // 보상 시스템 활성화
        if (rewardSystem != null)
            rewardSystem.ShowRewardUI();
    }

    /// <summary>스킬 선택 완료 → 다음 방</summary>
    public void OnSkillSelected()
    {
        if (currentState != GameState.Reward) return;

        currentState = GameState.Playing;
        Debug.Log("[GameManager] 스킬 선택 완료 → 다음 방 진행");

        // 다음 방 로드 (향후 구현)
    }

    /// <summary>플레이어 사망</summary>
    public void OnPlayerDead()
    {
        currentState = GameState.GameOver;
        Debug.Log("[GameManager] 게임 오버");
    }

    // ── 플레이어 관리 (PlayerManager로 위임) ──────

    /// <summary>현재 플레이어 반환</summary>
    public PlayerEntity GetPlayer() => playerManager?.GetPlayer();

    /// <summary>가장 가까운 플레이어 반환</summary>
    public PlayerEntity GetNearestPlayer(Vector3 position) => playerManager?.GetNearestPlayer(position);

    /// <summary>모든 플레이어 반환</summary>
    public PlayerEntity[] GetAllPlayers() => playerManager?.GetAllPlayers() ?? System.Array.Empty<PlayerEntity>();

    // ── 상태 조회 ──────────────────────────

    public GameState CurrentState => currentState;
    public bool IsPlaying => currentState == GameState.Playing;
}
