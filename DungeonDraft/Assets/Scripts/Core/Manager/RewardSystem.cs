using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 스킬 보상 시스템
///
/// 역할:
/// - 스킬 선택지 생성 (패시브 60% / 액티브 40%)
/// - 리롤권 관리
/// - 플레이어 스킬 할당
/// - 연패 보정
/// </summary>
public class RewardSystem : BaseSubGameManager
{
    [SerializeField] private SkillTable skillTable;
    [SerializeField] private int choiceCount = 3;
    [SerializeField] private int initialRerolls = 3;

    private SkillData[] currentChoices;
    private int rerollsRemaining;
    private int consecutiveLosses = 0;
    private PlayerEntity player;
    private SkillComponent skillComponent;

    protected override void Awake()
    {
        base.Awake();
        rerollsRemaining = initialRerolls;
    }

    protected override void OnInitialize()
    {
        if (skillTable == null)
            skillTable = ResourceManager.Instance.Table.GetSkillTable();

        if (skillTable == null)
            Debug.LogError("[RewardSystem] SkillTable을 찾을 수 없음");
    }

    // ── 보상 UI 표시 ────────────────────────

    /// <summary>보상 UI 활성화</summary>
    public void ShowRewardUI()
    {
        player = GameManager.GetPlayer();
        if (player == null) return;

        skillComponent = player.GetComponent<SkillComponent>();
        if (skillComponent == null) return;

        GenerateChoices();
        Debug.Log($"[RewardSystem] 스킬 선택지 생성: {currentChoices.Length}개");

        // TODO: UI에 currentChoices 표시
    }

    // ── 선택지 생성 ────────────────────────

    /// <summary>스킬 선택지 생성 (패시브 60% / 액티브 40%)</summary>
    private void GenerateChoices()
    {
        currentChoices = new SkillData[choiceCount];

        for (int i = 0; i < choiceCount; i++)
        {
            currentChoices[i] = SampleSkillByWeight();
        }
    }

    /// <summary>가중치 기반 스킬 샘플링</summary>
    private SkillData SampleSkillByWeight()
    {
        // 패시브 60% / 액티브 40%
        bool isPassive = Random.value < 0.6f;
        string category = isPassive ? "Passive" : "Active";

        var candidates = skillTable.GetByCategory(category);
        if (candidates == null || candidates.Count == 0)
        {
            Debug.LogWarning($"[RewardSystem] {category} 스킬이 없음");
            return null;
        }

        // 랜덤 선택
        return candidates[Random.Range(0, candidates.Count)];
    }

    // ── 스킬 선택 ───────────────────────────

    /// <summary>스킬 선택 및 할당</summary>
    public void SelectSkill(int choiceIndex)
    {
        if (choiceIndex < 0 || choiceIndex >= currentChoices.Length)
        {
            Debug.LogError("[RewardSystem] 유효하지 않은 선택");
            return;
        }

        var selectedSkill = currentChoices[choiceIndex];
        if (selectedSkill == null) return;

        // 플레이어에게 스킬 할당
        skillComponent.TryAddSkill(selectedSkill);
        Debug.Log($"[RewardSystem] {selectedSkill.skillName} 획득");

        // 다음 방 진행
        GameManager.NotifySkillSelected();
    }

    // ── 리롤 ──────────────────────────────

    /// <summary>리롤권 사용</summary>
    public void Reroll()
    {
        if (rerollsRemaining <= 0)
        {
            Debug.Log("[RewardSystem] 리롤권 없음");
            return;
        }

        rerollsRemaining--;
        GenerateChoices();
        Debug.Log($"[RewardSystem] 리롤 - 남은 권수: {rerollsRemaining}");

        // TODO: UI 업데이트
    }

    // ── 연패 보정 ────────────────────────

    /// <summary>패배 시 연패 카운터 증가</summary>
    public void OnLoss()
    {
        consecutiveLosses++;
        Debug.Log($"[RewardSystem] 연패: {consecutiveLosses}회");

        // TODO: 보상 풀 품질 조절 로직
    }

    /// <summary>승리 시 연패 리셋</summary>
    public void OnWin()
    {
        consecutiveLosses = 0;
    }

    // ── 상태 조회 ────────────────────────

    public SkillData[] CurrentChoices => currentChoices;
    public int RerollsRemaining => rerollsRemaining;

    // ── 게임 상태 훅 ────────────────────

    public override void OnRoomClear()
    {
        ShowRewardUI();
    }
}
