using UnityEngine;

/// <summary>
/// GameManager에 종속되는 하위 매니저의 추상 기반 클래스
///
/// 초기화 계약:
/// - Unity Awake() 순서는 비결정적이므로 외부 의존성 접근 금지
/// - GameManager.Initialize()에서 명시적으로 Initialize(GameManager)를 호출함
/// - ResourceManager 접근 및 다른 매니저 참조는 OnInitialize() 이후에 수행
///
/// 게임 상태 수명주기:
/// - OnGameStart(): 게임 시작 (무기 선택 완료, 첫 방 시작)
/// - OnRoomClear(): 방 클리어 (모든 미니언 사망)
/// - OnNextRound(): 스킬 선택 완료 → 다음 방 진행
/// - OnGameOver(): 플레이어 사망 → 게임 오버
/// </summary>
public abstract class BaseSubGameManager : MonoBehaviour
{
    protected GameManager GameManager { get; private set; }
    private bool isInitialized;

    // ── Unity 수명주기 ────────────────────

    /// <summary>Unity Awake: 자신의 컴포넌트만 접근. 외부 의존성 금지.</summary>
    protected virtual void Awake() { }

    // ── 초기화 계약 ──────────────────────

    /// <summary>
    /// GameManager가 Awake 완료 후 명시적으로 호출.
    /// 이 시점에서 GameManager 참조와 ResourceManager 접근이 보장됨.
    /// </summary>
    public void Initialize(GameManager gameManager)
    {
        if (isInitialized)
        {
            Debug.LogWarning($"[{GetType().Name}] 이미 초기화됨. 중복 호출 무시.");
            return;
        }

        GameManager = gameManager;
        isInitialized = true;
        OnInitialize();
    }

    /// <summary>초기화 로직 구현 지점. ResourceManager 접근 가능.</summary>
    protected virtual void OnInitialize() { }

    // ── 게임 상태 수명주기 훅 ────────────

    /// <summary>게임 시작 (무기 선택 완료, 첫 방 시작)</summary>
    public virtual void OnGameStart() { }

    /// <summary>방 클리어 (모든 미니언 사망)</summary>
    public virtual void OnRoomClear() { }

    /// <summary>스킬 선택 완료 → 다음 방 진행</summary>
    public virtual void OnNextRound() { }

    /// <summary>플레이어 사망 → 게임 오버</summary>
    public virtual void OnGameOver() { }

    // ── 상태 조회 ────────────────────────

    /// <summary>초기화 완료 여부</summary>
    public bool IsInitialized => isInitialized;
}
