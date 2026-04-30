using UnityEngine;

public abstract class UIBase : MonoBehaviour
{
    public interface IUIData
    {

    }

    public virtual void Init(IUIData data = null)
    {
        FillComponents();
    }
    public virtual void OnShow() { }
    public virtual void OnHide() { }
    public virtual void OnDestroy() { }

    public void Show()
    {
        gameObject.SetActive(true);
        OnShow();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        OnHide();
    }


    [ContextMenu("AutoFillComponent")]
    private void AutoFillComponent()
    {
        FillComponents();
    }

    protected virtual void FillComponents()
    {

    }

    /// <summary>제네릭 컴포넌트 자동 할당 (현재 오브젝트 우선, 자식은 이름 매칭)</summary>
    protected void AutoFill<T>(ref T component, string fieldName = "") where T : Component
    {
        if (component == null)
        {
            // 1. 현재 오브젝트에서 찾기 (이름 상관없이)
            if (TryGetComponent<T>(out component))
                return;

            // 2. 자식에서 찾기 (필드명과 오브젝트 이름이 같은 경우만)
            if (!string.IsNullOrEmpty(fieldName))
            {
                var children = GetComponentsInChildren<T>();
                foreach (var child in children)
                {
                    if (child.gameObject.name == fieldName)
                    {
                        component = child;
                        Debug.LogWarning($"{fieldName} component is not assigned in {gameObject.name}, but found in children with matching name. Auto-assigning.");
                        return;
                    }
                }
            }

            // 찾지 못한 경우
            if (component == null && !string.IsNullOrEmpty(fieldName))
                Debug.LogWarning($"{fieldName} component could not be found in {gameObject.name} or its children with matching name.");
        }
    }
}
