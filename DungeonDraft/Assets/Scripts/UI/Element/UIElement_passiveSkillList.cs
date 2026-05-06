using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class UIElement_passiveSkillList : UIElement_base
{
    public class Data : IUIElementData
    {
        public SkillComponent skillComponent;
    }

    [SerializeField] private Transform skillItemContainer;
    [SerializeField] private GameObject passiveSkillItemPrefab;
    [SerializeField] private RectTransform listRectTransform;
    [SerializeField] private int maxDisplayCount = 3;

    private SkillComponent skillComponent;
    private List<GameObject> displayedItems = new();

    public override void Initialize(IUIElementData data)
    {
        if (data is Data passiveData)
            skillComponent = passiveData.skillComponent;

        base.Initialize(data);

        if (skillComponent != null)
            UpdatePassiveSkillList();
    }

    private void LateUpdate()
    {
        if (skillComponent != null)
            RefreshPassiveSkillDisplay();
    }

    private void UpdatePassiveSkillList()
    {
        ClearItems();

        if (skillComponent == null) return;

        var slots = skillComponent.Slots;
        var passiveSkills = new List<SkillSlot>();

        foreach (var slot in slots)
        {
            if (slot.Data.category == "Passive")
                passiveSkills.Add(slot);
        }

        for (int i = 0; i < passiveSkills.Count && i < maxDisplayCount; i++)
        {
            var slot = passiveSkills[i];
            var itemGO = Instantiate(passiveSkillItemPrefab, skillItemContainer);
            var item = itemGO.GetComponent<UIElement_passiveSkillItem>();
            if (item != null)
                item.SetPassiveSkill(slot);
            displayedItems.Add(itemGO);
        }

        AdjustListSize();
    }

    private void RefreshPassiveSkillDisplay()
    {
        if (skillComponent == null) return;

        var slots = skillComponent.Slots;
        var passiveSkills = new List<SkillSlot>();

        foreach (var slot in slots)
        {
            if (slot.Data.category == "Passive")
                passiveSkills.Add(slot);
        }

        if (passiveSkills.Count != displayedItems.Count)
            UpdatePassiveSkillList();
    }

    private void ClearItems()
    {
        foreach (var item in displayedItems)
            Destroy(item);
        displayedItems.Clear();
    }

    private void AdjustListSize()
    {
        if (listRectTransform == null) return;

        float itemHeight = passiveSkillItemPrefab != null
            ? passiveSkillItemPrefab.GetComponent<RectTransform>().rect.height
            : 50f;

        float totalHeight = displayedItems.Count * itemHeight;
        listRectTransform.sizeDelta = new Vector2(listRectTransform.sizeDelta.x, totalHeight);
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        if (skillItemContainer == null)
            skillItemContainer = transform.Find("SkillItemContainer");
        if (listRectTransform == null)
            listRectTransform = GetComponent<RectTransform>();
    }
}
