using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIElement_passiveSkillItem : UIElement_base
{
    [SerializeField] private Image skillIconImage;
    [SerializeField] private TMP_Text skillNameText;
    [SerializeField] private TMP_Text tierText;

    private SkillSlot skillSlot;

    public void SetPassiveSkill(SkillSlot slot)
    {
        skillSlot = slot;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (skillSlot == null)
            return;

        skillIconImage.sprite = skillSlot.Data.icon;
        skillNameText.text = skillSlot.Data.skillName;
        tierText.text = $"Tier {skillSlot.CurrentTier}";
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref skillIconImage, "SkillIcon");
        AutoFill(ref skillNameText, "SkillName");
        AutoFill(ref tierText, "TierText");
    }
}
