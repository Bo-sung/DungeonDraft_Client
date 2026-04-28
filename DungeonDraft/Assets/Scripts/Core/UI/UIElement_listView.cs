using System.Collections.Generic;
using UnityEngine;

public abstract class UIElement_listView<TItem, TData> : UIElement_base
    where TItem : UIElement_listItem<TData>
{
    [SerializeField] protected TItem itemPrefab;
    [SerializeField] protected Transform contentPanel;

    protected readonly List<TItem> items = new();
    public System.Action<TData> onItemSelected;

    public void SetItems(TData[] dataList)
    {
        ClearItems();
        foreach (var d in dataList)
        {
            var item = Instantiate(itemPrefab, contentPanel);
            item.Bind(d);
            item.onSelected += HandleItemSelected;
            items.Add(item);
        }
    }

    public void SelectFirst()
    {
        if (items.Count > 0) HandleItemSelected(items[0].Data);
    }

    public void ClearItems()
    {
        foreach (var item in items)
        {
            item.onSelected -= HandleItemSelected;
            Destroy(item.gameObject);
        }
        items.Clear();
    }

    private void HandleItemSelected(TData data)
    {
        foreach (var item in items)
            item.SetSelected(EqualityComparer<TData>.Default.Equals(item.Data, data));
        onItemSelected?.Invoke(data);
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref contentPanel, "contentPanel");
    }
}
