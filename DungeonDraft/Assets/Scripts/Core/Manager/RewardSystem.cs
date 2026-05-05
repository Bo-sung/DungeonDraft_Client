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
    [SerializeField] private int choiceCount = 3;
    [SerializeField] private int initialRerolls = 3;

    private SkillTable skillTable;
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
        {
            DLog.Error("[RewardSystem] SkillTable을 찾을 수 없음");
            return;
        }

        DLog.Info("[RewardSystem] RewardSystem 초기화 완료");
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
        DLog.Info($"[RewardSystem] 스킬 선택지 생성: {currentChoices.Length}개");

        // UI 표시
        UIManager.Instance.Show(UIManager.UIType.RewardSelect,
            new UIRewardSelect.Data
            {
                choices = currentChoices,
                rerollsRemaining = rerollsRemaining,
                presenter = new RewardSelectPresenter(this)
            });
    }

    // ── 선택지 생성 ────────────────────────

    /// <summary>스킬 선택지 생성 (패시브 60% / 액티브 40%)</summary>
    private void GenerateChoices()
    {
        currentChoices = new SkillData[choiceCount];

        for (int i = 0; i < choiceCount; i++)
        {
            SkillData skill = null;
            int retries = 10;

            while (skill == null && retries > 0)
            {
                skill = SampleSkillByWeight();
                retries--;
            }

            currentChoices[i] = skill;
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
            DLog.Warning($"[RewardSystem] {category} 스킬이 없음");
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
            DLog.Error("[RewardSystem] 유효하지 않은 선택");
            return;
        }

        var selectedSkill = currentChoices[choiceIndex];
        if (selectedSkill == null) return;

        // 플레이어에게 스킬 할당
        skillComponent.TryAddSkill(selectedSkill);
        DLog.Info($"[RewardSystem] {selectedSkill.skillName} 획득");

        // 보상 UI 닫기
        UIManager.Instance.Hide(UIManager.UIType.RewardSelect);

        // 다음 방 진행
        GameManager.NotifySkillSelected();
    }

    // ── 리롤 ──────────────────────────────

    /// <summary>개별 선택지 리롤 (LOL 아레나 방식)</summary>
    public void RerollChoice(int choiceIndex)
    {
        if (choiceIndex < 0 || choiceIndex >= currentChoices.Length)
        {
            DLog.Error("[RewardSystem] 유효하지 않은 선택지 인덱스");
            return;
        }

        if (rerollsRemaining <= 0)
        {
            DLog.Info("[RewardSystem] 리롤권 없음");
            return;
        }

        rerollsRemaining--;
        currentChoices[choiceIndex] = SampleSkillByWeight();
        DLog.Info($"[RewardSystem] 선택지 {choiceIndex} 리롤 - 남은 권수: {rerollsRemaining}");

        // UI 업데이트
        var rewardUI = UIManager.Instance.GetController<UIRewardSelect>(UIManager.UIType.RewardSelect);
        if (rewardUI != null)
        {
            rewardUI.UpdateChoice(choiceIndex, currentChoices[choiceIndex]);
            rewardUI.UpdateRerollCount(rerollsRemaining);
        }
    }

    // ── 연패 보정 ────────────────────────

    /// <summary>패배 시 연패 카운터 증가</summary>
    public void OnLoss()
    {
        consecutiveLosses++;
        DLog.Info($"[RewardSystem] 연패: {consecutiveLosses}회");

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
