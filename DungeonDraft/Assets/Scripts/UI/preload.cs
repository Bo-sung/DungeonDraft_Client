using System.Collections;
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

        // 4. 씬 로드 이벤트 등록
        SceneManager.sceneLoaded += OnSceneLoaded;

        // 5. TitleScene으로 전환
        LoadTitleScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TitleScene")
        {
            GameFlowManager.Instance?.OnTitleSceneLoaded();
        }
        else if (scene.name == "TestScene")
        {
            Log("TestScene 로드 완료 - 게임 시작");
            GameManager gameManager = GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.StartGame(null);
            }
        }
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

        // ResourceManager 초기화 (테이블 로드 포함)
        ResourceManager.Instance.Initialize();
        Log("✓ 리소스 및 테이블 로드 완료");

        // 필요한 다른 데이터들도 여기서 로드
        // - 설정값 (음량, 해상도 등)
        // - 플레이어 저장 데이터

        Log("게임 데이터 로드 완료");
    }

    // ── 매니저 초기화 확인 ────────────────────

    private void InitializeManagers()
    {
        Log("매니저 초기화 중...");

        // GameManager 초기화 (자신의 컴포넌트들 확인 포함)
        var gameManager = GameManager.Instance;
        if (gameManager != null)
        {
            gameManager.Initialize();
            Log("✓ GameManager 초기화 완료");
        }
        else
        {
            LogError("✗ GameManager를 찾을 수 없음");
            return;
        }

        // GameFlowManager 초기화
        GameFlowManager.Instance.Initialize(gameManager);
        Log("✓ GameFlowManager 초기화 완료");

        Log("모든 매니저 초기화 완료");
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

