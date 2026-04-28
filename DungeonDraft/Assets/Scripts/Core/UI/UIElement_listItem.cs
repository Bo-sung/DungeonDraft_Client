using UnityEngine;

public abstract class UIElement_listItem<TData> : UIElement_base
{
    public System.Action<TData> onSelected;
    public TData Data { get; private set; }

    public void Bind(TData data)
    {
        Data = data;
        OnBind(data);
    }

    protected abstract void OnBind(TData data);
    public abstract void SetSelected(bool selected);
    protected void NotifySelected() => onSelected?.Invoke(Data);
}
