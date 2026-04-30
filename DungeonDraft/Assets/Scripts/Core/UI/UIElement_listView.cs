using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(LayoutGroup))]
public abstract class UIElement_listView<TItem, TData> : UIElement_base
    where TItem : UIElement_listItem<TData>
{
    [SerializeField] protected TItem itemPrefab;

    protected readonly List<TItem> items = new();
    public System.Action<TData> onItemSelected;

    public void SetItems(TData[] dataList)
    {
        Debug.Log($"[UIElement_listView] SetItems called with {dataList?.Length ?? 0} items, itemPrefab={itemPrefab}");
        if (itemPrefab == null)
        {
            Debug.LogError($"[UIElement_listView] itemPrefab is null on {gameObject.name}!");
            return;
        }

        ClearItems();
        foreach (var d in dataList)
        {
            var item = Instantiate(itemPrefab, transform);
            Debug.Log($"[UIElement_listView] Created item: {item.gameObject.name}");
            item.Bind(d);
            item.Initialize(null);
            item.onSelected += HandleItemSelected;
            items.Add(item);
        }
        Debug.Log($"[UIElement_listView] SetItems completed with {items.Count} items");
    }

    public void SelectFirst()
    {
        Debug.Log($"[UIElement_listView] SelectFirst called, items.Count={items.Count}");
        if (items.Count > 0)
        {
            Debug.Log($"[UIElement_listView] Selecting first item: {items[0].Data}");
            HandleItemSelected(items[0].Data);
        }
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
        Debug.Log($"[UIElement_listView] HandleItemSelected called with data={data}");
        foreach (var item in items)
            item.SetSelected(EqualityComparer<TData>.Default.Equals(item.Data, data));
        Debug.Log($"[UIElement_listView] Invoking onItemSelected, callback={onItemSelected != null}");
        onItemSelected?.Invoke(data);
    }

    protected override void FillComponents()
    {
        base.FillComponents();
    }
}
