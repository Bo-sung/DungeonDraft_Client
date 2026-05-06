using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIElement_skillSlot : UIElement_base
{
    [SerializeField] private Image skillIconImage;
    [SerializeField] private TMP_Text skillNameText;
    [SerializeField] private TMP_Text cooldownText;
    [SerializeField] private Image cooldownImage;
    [SerializeField] private int slotIndex = 0;

    private SkillComponent skillComponent;
    private SkillSlot currentSlot;

    public override void Initialize(IUIElementData data)
    {
        base.Initialize(data);
    }

    public void SetSkillComponent(SkillComponent skillComp, int index)
    {
        skillComponent = skillComp;
        slotIndex = index;
        UpdateDisplay();
    }

    private void LateUpdate()
    {
        if (skillComponent == null) return;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (skillComponent == null)
        {
            skillIconImage.sprite = null;
            skillNameText.text = "-";
            cooldownText.text = "";
            cooldownImage.fillAmount = 0f;
            return;
        }

        var slots = skillComponent.Slots;
        if (slotIndex >= slots.Count)
        {
            skillIconImage.sprite = null;
            skillNameText.text = "-";
            cooldownText.text = "";
            cooldownImage.fillAmount = 0f;
            return;
        }

        currentSlot = slots[slotIndex];
        skillIconImage.sprite = currentSlot.Data.icon;
        skillNameText.text = currentSlot.Data.skillName;

        if (currentSlot.IsReady)
        {
            cooldownText.text = "Ready";
            cooldownImage.fillAmount = 0f;
        }
        else
        {
            float remaining = currentSlot.CooldownRemaining;
            cooldownText.text = $"{remaining:F1}s";
            cooldownImage.fillAmount = currentSlot.CooldownRatio;
        }
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref skillIconImage, "SkillIcon");
        AutoFill(ref skillNameText, "SkillName");
        AutoFill(ref cooldownText, "CooldownText");
        AutoFill(ref cooldownImage, "CooldownImage");
    }
}
