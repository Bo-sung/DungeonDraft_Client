using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 프리로드 매니저
///
/// 역할:
/// - 게임 데이터 로드 (WeaponTable, SkillTable 등)
/// - GameManager 프리펩 생성 및 초기화
/// - 로드 완료 후 TitleScene으로 전환
/// </summary>
public class Preloader : MonoBehaviour
{
    [SerializeField] private GameObject gameManagerPrefab;
    [SerializeField] private bool showLoadingLog = true;

    private void Start()
    {
        Log("프리로드 시작");

        // 1. GameManager 프리펩 생성
        CreateGameManager();

        // 2. 게임 데이터 로드
        LoadGameData();

        // 3. 매니저 초기화 확인
        InitializeManagers();

        // 4. TitleScene으로 전환
        LoadTitleScene();
    }

    // ── GameManager 생성 ────────────────────

    private void CreateGameManager()
    {
        Log("GameManager 생성 중...");

        if (gameManagerPrefab == null)
        {
            LogError("gameManagerPrefab이 지정되지 않았습니다");
            return;
        }

        // GameManager 프리펩 인스턴스 생성
        GameObject gameManagerGO = Instantiate(gameManagerPrefab);
        gameManagerGO.name = "GameManager"; // 이름 정리

        Log("✓ GameManager 생성 완료");
    }

    // ── 게임 데이터 로드 ────────────────────

    private void LoadGameData()
    {
        Log("게임 데이터 로드 중...");

        // SkillTable 로드
        var skillTable = Resources.Load<SkillTable>(GameConstants.PATH_SKILL_TABLE);
        if (skillTable != null)
        {
            Log("✓ SkillTable 로드 완료");
        }
        else
        {
            LogWarning("✗ SkillTable 로드 실패");
        }

        // WeaponTable 로드 (아직 미구현)
        // TODO: WeaponTable 생성 및 로드
        // var weaponTable = Resources.Load<WeaponTable>(GameConstants.PATH_WEAPON_TABLE);

        // 필요한 다른 데이터들도 여기서 로드
        // - 설정값 (음량, 해상도 등)
        // - 플레이어 저장 데이터
        // - 각종 테이블

        Log("게임 데이터 로드 완료");
    }

    // ── 매니저 초기화 확인 ────────────────────

    private void InitializeManagers()
    {
        Log("매니저 초기화 확인 중...");

        // GameManager 확인
        var gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null)
            Log("✓ GameManager 준비 완료");
        else
        {
            LogError("✗ GameManager를 찾을 수 없음");
            return;
        }

        // UIManager 확인
        if (UIManager.Instance != null)
            Log("✓ UIManager 준비 완료");
        else
            LogWarning("✗ UIManager를 찾을 수 없음");

        // GameFlowManager 확인
        if (GameFlowManager.Instance != null)
            Log("✓ GameFlowManager 준비 완료");
        else
            LogWarning("✗ GameFlowManager를 찾을 수 없음");

        // PlayerManager 확인
        var playerManager = gameManager.GetComponent<PlayerManager>();
        if (playerManager != null)
            Log("✓ PlayerManager 준비 완료");
        else
            LogWarning("✗ PlayerManager를 찾을 수 없음");

        // RoomManager 확인
        var roomManager = gameManager.GetComponent<RoomManager>();
        if (roomManager != null)
            Log("✓ RoomManager 준비 완료");
        else
            LogWarning("✗ RoomManager를 찾을 수 없음");

        // RewardSystem 확인
        var rewardSystem = gameManager.GetComponent<RewardSystem>();
        if (rewardSystem != null)
            Log("✓ RewardSystem 준비 완료");
        else
            LogWarning("✗ RewardSystem을 찾을 수 없음");

        Log("모든 매니저 초기화 확인 완료");
    }

    // ── 씬 전환 ────────────────────────────

    private void LoadTitleScene()
    {
        Log("TitleScene으로 전환...");
        SceneManager.LoadScene("TitleScene");
    }

    // ── 로그 헬퍼 ───────────────────────────

    private void Log(string message)
    {
        if (showLoadingLog)
            Debug.Log($"[Preloader] {message}");
    }

    private void LogWarning(string message)
    {
        Debug.LogWarning($"[Preloader] {message}");
    }

    private void LogError(string message)
    {
        Debug.LogError($"[Preloader] {message}");
    }
}

