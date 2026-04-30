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
    private WeaponData pendingWeapon;
    private UIManager uIManager;
    private GameFlowManager gameFlowManager;
    private ResourceManager resourceManager;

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
        uIManager = UIManager.Instance;
        gameFlowManager = GameFlowManager.Instance;
        resourceManager = ResourceManager.Instance;
    }

    /// <summary>선택된 무기 저장</summary>
    public void SetSelectedWeapon(WeaponData weaponData)
    {
        pendingWeapon = weaponData;
        Debug.Log($"[GameManager] 무기 선택 저장: {weaponData.weaponName}");
    }

    /// <summary>매니저 초기화 및 상태 확인</summary>
    public void Initialize()
    {
        Debug.Log("[GameManager] 매니저 초기화 확인 중...");

        // 자신의 컴포넌트들 확인
        if (playerManager != null)
            Debug.Log("[GameManager] ✓ PlayerManager 준비 완료");
        else
            Debug.LogWarning("[GameManager] ✗ PlayerManager를 찾을 수 없음");

        if (rewardSystem != null)
            Debug.Log("[GameManager] ✓ RewardSystem 준비 완료");
        else
            Debug.LogWarning("[GameManager] ✗ RewardSystem을 찾을 수 없음");

        if (roomManager != null)
            Debug.Log("[GameManager] ✓ RoomManager 준비 완료");
        else
            Debug.LogWarning("[GameManager] ✗ RoomManager를 찾을 수 없음");

        // 싱글톤 매니저들 확인
        if (uIManager != null)
            Debug.Log("[GameManager] ✓ UIManager 준비 완료");
        else
            Debug.LogWarning("[GameManager] ✗ UIManager를 찾을 수 없음");

        if (gameFlowManager != null)
            Debug.Log("[GameManager] ✓ GameFlowManager 준비 완료");
        else
            Debug.LogWarning("[GameManager] ✗ GameFlowManager를 찾을 수 없음");

        if (resourceManager != null)
            Debug.Log("[GameManager] ✓ ResourceManager 준비 완료");
        else
            Debug.LogWarning("[GameManager] ✗ ResourceManager를 찾을 수 없음");

        Debug.Log("[GameManager] 매니저 초기화 완료");
    }

    // ── 게임 시작 ──────────────────────────

    /// <summary>무기 선택 후 게임 시작</summary>
    public void StartGame(WeaponData weaponData)
    {
        if (playerManager == null)
        {
            Debug.LogError("[GameManager] PlayerManager를 찾을 수 없음");
            return;
        }

        // weaponData가 null이면 pendingWeapon 사용
        if (weaponData == null)
        {
            weaponData = pendingWeapon;
        }

        if (weaponData == null)
        {
            Debug.LogError("[GameManager] WeaponData가 null");
            return;
        }

        // 플레이어 스폰 (TestScene에서는 항상 새로 생성)
        // 이전 씬의 파괴된 플레이어 제거
        var player = playerManager.GetPlayer();
        if (player != null && !player.gameObject.scene.isLoaded)
        {
            playerManager.UnregisterPlayer(player);
            player = null;
        }

        if (player == null)
        {
            player = playerManager.SpawnPlayer();
        }

        if (player == null)
        {
            Debug.LogError("[GameManager] 플레이어 생성 실패");
            return;
        }

        // 무기 프리펩 로드 및 인스턴스화
        var weaponPrefab = ResourceManager.Instance.LoadWeapon(weaponData.weaponName);
        if (weaponPrefab == null)
        {
            Debug.LogError($"[GameManager] 무기 프리펩을 찾을 수 없음: {weaponData.weaponName}");
            return;
        }

        var weapon = Instantiate(weaponPrefab, player.transform);
        Debug.Log($"[GameManager] 무기 인스턴스화: {weaponData.weaponName}");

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
