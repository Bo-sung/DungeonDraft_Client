using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 게임 전체 플로우 관리 (모노싱글톤)
///
/// 역할:
/// - 앱 전체 상태 관리 (Title → WeaponSelect → Game → Reward → ...)
/// - Presenter 역할 (TitlePresenter, WeaponSelectPresenter)
/// - 씬 전환 관리
/// </summary>
public class GameFlowManager : MonoBehaviour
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
    public static GameFlowManager Instance => instance;

    private FlowState flowState = FlowState.Title;
    private WeaponBase selectedWeapon;

    private GameManager gameManager;
    private UIManager uiManager;
    private PlayerManager playerManager;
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

        gameManager = FindFirstObjectByType<GameManager>();
        uiManager = UIManager.Instance;
        playerManager = gameManager?.GetComponent<PlayerManager>();
        roomManager = gameManager?.GetComponent<RoomManager>();

        Debug.Log("[GameFlowManager] 초기화 완료");
    }

    // ── Title 화면 (IUITitlePresenter 구현) ────

    /// <summary>타이틀 - 게임 시작 버튼</summary>
    public void OnTitleStartButtonClicked()
    {
        Debug.Log("[GameFlowManager] 게임 시작 클릭 → 무기 선택");
        flowState = FlowState.WeaponSelect;

        // 무기 목록 가져오기
        var weapons = GetAvailableWeapons();

        // UI 전환 (무기 데이터 전달)
        uiManager.Hide(UIManager.UIType.MainMenu);
        uiManager.Show(UIManager.UIType.WeaponSelect,
            new UIWeaponSelect.Data { weapons = weapons });
    }

    /// <summary>선택 가능한 무기 목록 조회</summary>
    private WeaponData[] GetAvailableWeapons()
    {
        // TODO: 실제 게임에서는 WeaponTable이나 UnlockManager에서 조회
        // 지금은 씬에 있는 모든 WeaponBase에서 WeaponData 추출
        var weaponBases = FindObjectsByType<WeaponBase>(FindObjectsSortMode.None);
        var weaponDatas = new WeaponData[weaponBases.Length];

        for (int i = 0; i < weaponBases.Length; i++)
        {
            if (weaponBases[i].Data != null)
                weaponDatas[i] = weaponBases[i].Data;
        }

        return weaponDatas;
    }

    /// <summary>타이틀 - 설정 버튼</summary>
    public void OnTitleSettingButtonClicked()
    {
        Debug.Log("[GameFlowManager] 설정 열기");
        uiManager.Show(UIManager.UIType.Settings);
    }

    /// <summary>타이틀 - 종료 버튼</summary>
    public void OnTitleExitButtonClicked()
    {
        Debug.Log("[GameFlowManager] 게임 종료");
        Application.Quit();
    }

    // ── WeaponSelect 화면 (IWeaponSelectPresenter 구현) ────

    /// <summary>무기 선택</summary>
    public void OnWeaponSelected(WeaponBase weapon)
    {
        selectedWeapon = weapon;
        Debug.Log($"[GameFlowManager] 무기 선택: {weapon.Data.weaponName}");
    }

    /// <summary>무기 선택 - 게임 시작 버튼</summary>
    public void OnWeaponSelectGameStartButtonClicked()
    {
        if (selectedWeapon == null)
        {
            Debug.LogWarning("[GameFlowManager] 무기가 선택되지 않음");
            return;
        }

        Debug.Log("[GameFlowManager] 게임 시작");
        flowState = FlowState.Game;

        // GameManager에서 게임 시작
        if (gameManager != null)
            gameManager.StartGame(selectedWeapon);

        // TestScene으로 이동
        SceneManager.LoadScene("TestScene");
    }

    /// <summary>무기 선택 - 뒤로 버튼</summary>
    public void OnWeaponSelectBackButtonClicked()
    {
        Debug.Log("[GameFlowManager] 무기 선택 취소 → 타이틀");
        flowState = FlowState.Title;

        uiManager.Hide(UIManager.UIType.WeaponSelect);
        uiManager.Show(UIManager.UIType.MainMenu);
    }

    // ── Game 화면 ────

    /// <summary>게임 - 방 클리어 (RoomManager에서 호출)</summary>
    public void OnGameRoomClear()
    {
        Debug.Log("[GameFlowManager] 방 클리어 → 보상");
        flowState = FlowState.Reward;

        gameManager?.OnRoomClear();
    }

    /// <summary>게임 - 플레이어 사망</summary>
    public void OnGamePlayerDead()
    {
        Debug.Log("[GameFlowManager] 플레이어 사망 → 게임 오버");
        flowState = FlowState.GameOver;

        gameManager?.OnPlayerDead();
        uiManager.Show(UIManager.UIType.GameOver);
    }

    // ── Reward 화면 ────

    /// <summary>보상 - 스킬 선택 완료 (RewardSystem에서 호출)</summary>
    public void OnRewardSkillSelected()
    {
        Debug.Log("[GameFlowManager] 스킬 선택 완료 → 다음 라운드");
        flowState = FlowState.Game;

        gameManager?.OnSkillSelected();
    }

    // ── 상태 조회 ────

    public FlowState CurrentFlowState => flowState;

    public bool IsInGame => flowState == FlowState.Game;
    public bool IsInTitle => flowState == FlowState.Title;
    public bool IsInWeaponSelect => flowState == FlowState.WeaponSelect;
}
