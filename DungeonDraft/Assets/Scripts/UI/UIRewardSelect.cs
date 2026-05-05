using TMPro;
using UnityEngine;

public class UIRewardSelect : UIBase
{
    public interface IPresenter
    {
        void OnChoiceSelected(int choiceIndex);
        void OnChoiceRerolled(int choiceIndex);
        void OnConfirmClicked();
    }

    public class Data : IUIData
    {
        public SkillData[] choices;
        public int rerollsRemaining;
        public IPresenter presenter;
    }

    [SerializeField]
    private TMP_Text titleText;
    [SerializeField]
    private Transform skillChoicesContainer;  // 카드들이 들어갈 컨테이너
    [SerializeField]
    private UIElement_skillChoice skillChoicePrefab;  // 카드 프리펩
    [SerializeField]
    private TMP_Text rerollCountText;
    [SerializeField]
    private UIElement_button confirmBtn;

    private UIElement_skillChoice[] skillChoices;
    private int selectedIndex = -1;
    private IPresenter presenter;

    public override void Init(IUIData data = null)
    {
        base.Init(data);

        selectedIndex = -1;
        confirmBtn.interactable = false;
        confirmBtn.Initialize(null);

        if (data is Data rewardData)
        {
            presenter = rewardData.presenter;
            titleText.text = "스킬 선택";

            // 기존 카드 모두 제거
            RemoveAllChoices();

            // 새 카드 생성
            CreateChoices(rewardData.choices);
            UpdateRerollCount(rewardData.rerollsRemaining);
        }

        // 기존 이벤트 지우고 재등록
        RemoveEvent();
        AddEvent();
    }

    public override void OnShow()
    {
        base.OnShow();
        RemoveEvent();
        AddEvent();
    }

    public override void OnHide()
    {
        base.OnHide();
        RemoveEvent();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        RemoveEvent();
        RemoveAllChoices();
    }

    // ── 선택지 관리 ────────────────────────

    /// <summary>카드 동적 생성</summary>
    private void CreateChoices(SkillData[] choices)
    {
        skillChoices = new UIElement_skillChoice[choices.Length];

        for (int i = 0; i < choices.Length; i++)
        {
            // 프리펩에서 카드 생성
            UIElement_skillChoice card = Instantiate(skillChoicePrefab, skillChoicesContainer);
            skillChoices[i] = card;

            if (choices[i] != null)
            {
                card.SetSkill(choices[i], i);
                AddChoiceEvent(card);
            }
        }

        DLog.Info($"[UIRewardSelect] 카드 {skillChoices.Length}개 생성");
    }

    /// <summary>모든 카드 제거</summary>
    private void RemoveAllChoices()
    {
        if (skillChoices == null) return;

        foreach (var card in skillChoices)
        {
            if (card != null)
                Destroy(card.gameObject);
        }

        skillChoices = null;
        selectedIndex = -1;
    }

    /// <summary>개별 선택지 갱신 (리롤 시)</summary>
    public void UpdateChoice(int index, SkillData skill)
    {
        if (index >= 0 && index < skillChoices.Length)
        {
            // 기존 카드 제거
            Destroy(skillChoices[index].gameObject);

            // 새 카드 생성
            UIElement_skillChoice card = Instantiate(skillChoicePrefab, skillChoicesContainer);
            skillChoices[index] = card;

            if (skill != null)
            {
                card.SetSkill(skill, index);
                AddChoiceEvent(card);
            }

            DLog.Info($"[UIRewardSelect] 선택지 {index} 카드 교체");
        }
    }

    // ── 리롤권 갱신 ────────────────────────

    public void UpdateRerollCount(int remaining)
    {
        rerollCountText.text = $"남은 리롤권: {remaining}";
    }

    // ── 이벤트 ────────────────────────────

    private void AddEvent()
    {
        if (presenter == null) return;

        confirmBtn.onClicked += OnConfirmClicked;

        if (skillChoices != null)
        {
            foreach (var card in skillChoices)
            {
                if (card != null)
                    AddChoiceEvent(card);
            }
        }
    }

    private void RemoveEvent()
    {
        confirmBtn.onClicked -= OnConfirmClicked;

        if (skillChoices != null)
        {
            foreach (var card in skillChoices)
            {
                if (card != null)
                    RemoveChoiceEvent(card);
            }
        }
    }

    /// <summary>카드 이벤트 등록</summary>
    private void AddChoiceEvent(UIElement_skillChoice card)
    {
        card.onChoiceClicked += OnChoiceClicked;
        card.onRerolled += OnChoiceRerolled;
    }

    /// <summary>카드 이벤트 해제</summary>
    private void RemoveChoiceEvent(UIElement_skillChoice card)
    {
        card.onChoiceClicked -= OnChoiceClicked;
        card.onRerolled -= OnChoiceRerolled;
    }

    private void OnChoiceClicked(int choiceIndex)
    {
        DLog.Info($"[UIRewardSelect] 선택지 {choiceIndex} 클릭");
        SelectChoice(choiceIndex);
        presenter?.OnChoiceSelected(choiceIndex);
    }

    /// <summary>선택지 선택 (시각 업데이트)</summary>
    private void SelectChoice(int choiceIndex)
    {
        // 기존 선택 해제
        if (selectedIndex >= 0 && selectedIndex < skillChoices.Length)
        {
            skillChoices[selectedIndex].SetSelected(false);
        }

        // 새 선택지 선택
        selectedIndex = choiceIndex;
        skillChoices[selectedIndex].SetSelected(true);
        confirmBtn.interactable = true;
    }

    /// <summary>확정 버튼 클릭</summary>
    private void OnConfirmClicked()
    {
        if (selectedIndex < 0 || selectedIndex >= skillChoices.Length)
        {
            DLog.Warning("[UIRewardSelect] 선택된 스킬이 없음");
            return;
        }

        DLog.Info($"[UIRewardSelect] 스킬 확정: {selectedIndex}");
        presenter?.OnConfirmClicked();
    }

    private void OnChoiceRerolled(int choiceIndex)
    {
        DLog.Info($"[UIRewardSelect] 선택지 {choiceIndex} 리롤");
        presenter?.OnChoiceRerolled(choiceIndex);
    }

    // ── 상태 조회 ──────────────────────

    public int SelectedIndex => selectedIndex;

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref titleText, "titleText");
        AutoFill(ref skillChoicesContainer, "skillChoicesContainer");
        AutoFill(ref skillChoicePrefab, "skillChoicePrefab");
        AutoFill(ref rerollCountText, "rerollCountText");
        AutoFill(ref confirmBtn, "confirmBtn");
    }
}
