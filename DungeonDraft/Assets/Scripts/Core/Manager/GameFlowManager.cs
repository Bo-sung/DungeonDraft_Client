using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 게임 전체 플로우 관리 (순수 C# 싱글톤)
///
/// 역할:
/// - 앱 전체 상태 관리 (Title → WeaponSelect → Game → Reward → ...)
/// - 게임 흐름 API 제공
/// - 씬 전환 관리
/// </summary>
public class GameFlowManager
{
    public enum FlowState
    {
        Title,          // 타이틀 화면
        WeaponSelect,   // 무기 선택
        Game,           // 게임 진행 중
        Reward,         // 보상 화면
        GameOver        // 게임 오버
    }

    private static GameFlowManager instance;
    public static GameFlowManager Instance => instance ??= new GameFlowManager();

    private FlowState flowState = FlowState.Title;

    private GameManager gameManager;
    private UIManager uiManager;
    private PlayerManager playerManager;
    private RoomManager roomManager;

    private GameFlowManager()
    {
        DLog.Info("[GameFlowManager] 싱글톤 인스턴스 생성");
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// <summary>GameManager, UIManager 등 의존성 초기화</summary>
    public void Initialize(GameManager gameManager)
    {
        this.gameManager = gameManager;
        uiManager = UIManager.Instance;
        playerManager = gameManager?.GetComponent<PlayerManager>();
        roomManager = gameManager?.GetComponent<RoomManager>();

        DLog.Info("[GameFlowManager] 초기화 완료");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TestScene" && flowState == FlowState.Game)
        {
            DLog.Info("[GameFlowManager] TestScene 로드 완료 → GameManager.StartGame() 호출");
            gameManager?.StartGame(null);
        }
    }

    // ── Title 화면 ────

    /// <summary>TitleScene 로드 완료</summary>
    public void OnTitleSceneLoaded()
    {
        uiManager.Show(UIManager.UIType.MainMenu,
            new UITitle.Data { titleText = "DungeonDraft", presenter = new TitlePresenter() });
    }

    // ── Game 화면 ────

    /// <summary>게임 - 방 클리어 (RoomManager에서 호출)</summary>
    public void OnGameRoomClear()
    {
        DLog.Info("[GameFlowManager] 방 클리어 → 보상");
        flowState = FlowState.Reward;

        gameManager?.OnRoomClear();
    }

    /// <summary>게임 - 플레이어 사망</summary>
    public void OnGamePlayerDead()
    {
        DLog.Info("[GameFlowManager] 플레이어 사망 → 게임 오버");
        flowState = FlowState.GameOver;

        gameManager?.OnPlayerDead();
        uiManager.Show(UIManager.UIType.GameOver);
    }

    // ── Reward 화면 ────

    /// <summary>보상 - 스킬 선택 완료 (RewardSystem에서 호출)</summary>
    public void OnRewardSkillSelected()
    {
        DLog.Info("[GameFlowManager] 스킬 선택 완료 → 다음 라운드");
        flowState = FlowState.Game;

        gameManager?.OnSkillSelected();
    }

    // ── 상태 관리 ────

    /// <summary>게임 흐름 상태 변경</summary>
    public void SetFlowState(FlowState state)
    {
        flowState = state;
        DLog.Info($"[GameFlowManager] 흐름 상태 변경: {state}");
    }

    // ── 상태 조회 ────

    public FlowState CurrentFlowState => flowState;

    public bool IsInGame => flowState == FlowState.Game;
    public bool IsInTitle => flowState == FlowState.Title;
    public bool IsInWeaponSelect => flowState == FlowState.WeaponSelect;
}
