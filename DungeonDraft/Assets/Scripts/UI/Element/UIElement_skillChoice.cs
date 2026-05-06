using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIElement_skillChoice : UIElement_base
{
    public delegate void OnChoiceClickedDelegate(int choiceIndex);
    public delegate void OnRerolledDelegate(int choiceIndex);

    public event OnChoiceClickedDelegate onChoiceClicked;
    public event OnRerolledDelegate onRerolled;

    [SerializeField]
    private Image skillIconImage;
    [SerializeField]
    private TMP_Text skillNameText;
    [SerializeField]
    private TMP_Text skillDescText;
    [SerializeField]
    private UIElement_button rerollBtn;
    [SerializeField]
    private Image cardImage;  // 카드 배경 (선택/미선택 하이라이트용)
    [SerializeField]
    private Button cardButton;  // 카드 클릭용

    private int choiceIndex;
    private SkillData currentSkill;
    private bool isSelected = false;

    // 색상 (인스펙터에서 설정 가능)
    [SerializeField]
    private Color selectedColor = new Color(1f, 1f, 1f, 1f);  // 흰색
    [SerializeField]
    private Color deselectedColor = new Color(0.7f, 0.7f, 0.7f, 1f);  // 회색

    public void SetSkill(SkillData skill, int index)
    {
        currentSkill = skill;
        choiceIndex = index;
        isSelected = false;

        if (skillIconImage != null && skill.icon != null)
            skillIconImage.sprite = skill.icon;
        skillNameText.text = skill.skillName;
        skillDescText.text = skill.description;
        rerollBtn.interactable = true;
        cardButton.interactable = true;

        UpdateCardVisuals();
        RemoveEvent();
        AddEvent();
    }

    public void Clear()
    {
        currentSkill = null;
        skillIconImage.sprite = null;
        skillNameText.text = "-";
        skillDescText.text = "-";
        rerollBtn.interactable = false;
        cardButton.interactable = false;
        isSelected = false;
        RemoveEvent();
    }

    /// <summary>카드 선택 상태 설정</summary>
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        UpdateCardVisuals();
    }

    /// <summary>카드 시각 업데이트</summary>
    private void UpdateCardVisuals()
    {
        if (cardImage != null)
        {
            cardImage.color = isSelected ? selectedColor : deselectedColor;
        }
    }

    protected override void AddEvent()
    {
        if (currentSkill != null)
        {
            cardButton.onClick.AddListener(OnCardClicked);
            rerollBtn.onClicked += OnRerollBtnClicked;
        }
    }

    protected override void RemoveEvent()
    {
        cardButton.onClick.RemoveListener(OnCardClicked);
        rerollBtn.onClicked -= OnRerollBtnClicked;
    }

    private void OnCardClicked()
    {
        onChoiceClicked?.Invoke(choiceIndex);
    }

    private void OnRerollBtnClicked()
    {
        onRerolled?.Invoke(choiceIndex);
    }

    /// <summary>현재 스킬 이름 반환</summary>
    public string GetSkillName()
    {
        return currentSkill != null ? currentSkill.skillName : "-";
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref skillIconImage, "SkillIcon");
        AutoFill(ref skillNameText, "skillNameText");
        AutoFill(ref skillDescText, "skillDescText");
        AutoFill(ref rerollBtn, "rerollBtn");
        AutoFill(ref cardImage, "cardImage");
        AutoFill(ref cardButton, "cardButton");
    }
}
