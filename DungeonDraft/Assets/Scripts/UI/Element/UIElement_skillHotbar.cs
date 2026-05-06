using UnityEngine;

public class UIElement_skillHotbar : UIElement_base
{
    public class Data : IUIElementData
    {
        public SkillComponent skillComponent;
    }

    [SerializeField] private UIElement_skillSlot[] skillSlots = new UIElement_skillSlot[4];

    private SkillComponent skillComponent;

    public override void Initialize(IUIElementData data)
    {
        if (data is Data hotbarData)
            skillComponent = hotbarData.skillComponent;

        base.Initialize(data);

        if (skillComponent != null)
        {
            for (int i = 0; i < skillSlots.Length; i++)
            {
                if (skillSlots[i] != null)
                    skillSlots[i].SetSkillComponent(skillComponent, i);
            }
        }
    }

    protected override void FillComponents()
    {
        base.FillComponents();

        for (int i = 0; i < skillSlots.Length; i++)
        {
            if (skillSlots[i] == null)
            {
                var child = transform.GetChild(i);
                if (child != null)
                    skillSlots[i] = child.GetComponent<UIElement_skillSlot>();
            }
        }
    }
}
