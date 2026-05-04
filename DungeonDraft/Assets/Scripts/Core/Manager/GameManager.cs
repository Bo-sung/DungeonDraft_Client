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
    private BaseSubGameManager[] subManagers;
    private WeaponData pendingWeapon;
    [SerializeField]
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

        // 하위 매니저 배열 구성 (Initialize 호출 시 사용)
        subManagers = new BaseSubGameManager[]
        {
            playerManager,
            roomManager,
            rewardSystem
        };

        if (uIManager == null)
            uIManager = UIManager.Instance;
        gameFlowManager = GameFlowManager.Instance;
        resourceManager = ResourceManager.Instance;
    }

    /// <summary>선택된 무기 저장</summary>
    public void SetSelectedWeapon(WeaponData weaponData)
    {
        pendingWeapon = weaponData;
        DLog.Info($"[GameManager] 무기 선택 저장: {weaponData.weaponName}");
    }

    /// <summary>하위 매니저들 초기화 (Preloader에서 ResourceManager.Initialize() 후 호출)</summary>
    public void Initialize()
    {
        DLog.Info("[GameManager] 하위 매니저 초기화 중...");

        // 하위 매니저들 순차 초기화
        foreach (var mgr in subManagers)
        {
            if (mgr != null)
                mgr.Initialize(this);
        }

        DLog.Info("[GameManager] 하위 매니저 초기화 완료");
    }

    // ── 게임 시작 ──────────────────────────

    /// <summary>무기 선택 후 게임 시작</summary>
    public void StartGame(WeaponData weaponData)
    {
        if (playerManager == null)
        {
            DLog.Error("[GameManager] PlayerManager를 찾을 수 없음");
            return;
        }

        // weaponData가 null이면 pendingWeapon 사용
        if (weaponData == null)
        {
            weaponData = pendingWeapon;
        }

        if (weaponData == null)
        {
            DLog.Error("[GameManager] WeaponData가 null");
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
            DLog.Error("[GameManager] 플레이어 생성 실패");
            return;
        }

        // 무기 프리펩 로드 및 인스턴스화
        var weaponPrefab = ResourceManager.Instance.LoadWeapon(weaponData.weaponName);
        if (weaponPrefab == null)
        {
            DLog.Error($"[GameManager] 무기 프리펩을 찾을 수 없음: {weaponData.weaponName}");
            return;
        }

        var weapon = Instantiate(weaponPrefab, player.transform);
        DLog.Info($"[GameManager] 무기 인스턴스화: {weaponData.weaponName}");

        // 무기 장착
        player.EquipWeapon(weapon);

        currentState = GameState.Playing;
        DLog.Info("[GameManager] 게임 시작");

        // HUD 표시 (플레이어 체력, 몬스터 체력바 관리)
        uIManager.Show(UIManager.UIType.HUD,
            new UIHUD.Data
            {
                player = player
            });

        // 하위 매니저에 게임 시작 브로드캐스트 (RoomManager.OnGameStart()에서 StartRoom() 호출)
        foreach (var mgr in subManagers)
            mgr?.OnGameStart();
    }

    // ── 상태 전환 ──────────────────────────

    /// <summary>RoomManager가 클리어 감지 시 호출 (단방향 통지)</summary>
    public void NotifyRoomClear()
    {
        if (currentState != GameState.Playing) return;

        currentState = GameState.Reward;
        DLog.Info("[GameManager] 방 클리어 → 보상 단계");

        // 하위 매니저에 클리어 브로드캐스트
        foreach (var mgr in subManagers)
            mgr?.OnRoomClear();
    }

    /// <summary>방 클리어 → 보상 상태 (GameFlowManager 호환성)</summary>
    public void OnRoomClear()
    {
        NotifyRoomClear();
    }

    /// <summary>RewardSystem이 스킬 선택 완료 시 호출 (단방향 통지)</summary>
    public void NotifySkillSelected()
    {
        if (currentState != GameState.Reward) return;

        currentState = GameState.Playing;
        DLog.Info("[GameManager] 스킬 선택 완료 → 다음 방 진행");

        // 하위 매니저에 다음 라운드 브로드캐스트
        foreach (var mgr in subManagers)
            mgr?.OnNextRound();
    }

    /// <summary>스킬 선택 완료 → 다음 방 (GameFlowManager 호환성)</summary>
    public void OnSkillSelected()
    {
        NotifySkillSelected();
    }

    /// <summary>플레이어 사망</summary>
    public void OnPlayerDead()
    {
        currentState = GameState.GameOver;
        DLog.Info("[GameManager] 게임 오버");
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
