using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIElement_base : MonoBehaviour
{
    public interface IUIElementData
    {

    }

    protected virtual void AddEvent() { }
    protected virtual void RemoveEvent() { }

    public virtual void Initialize(IUIElementData data)
    {
        RemoveEvent();
        AddEvent();
    }

    [ContextMenu("AutoFillComponent")]
    private void AutoFillComponent()
    {
        FillComponents();
    }

    protected virtual void FillComponents()
    {

    }

    /// <summary>자동으로 컴포넌트 할당</summary>
    protected void AutoFill<T>(ref T component, string fieldName = "") where T : Component
    {
        if (component == null)
        {
            if (!TryGetComponent<T>(out component))
            {
                component = GetComponentInChildren<T>();
                if (component != null)
                {
                    string name = string.IsNullOrEmpty(fieldName) ? typeof(T).Name : fieldName;
                    DLog.Warning($"{name} component is not assigned in {gameObject.name}, but found in children. Auto-assigning.");
                }
            }
        }
    }
}
