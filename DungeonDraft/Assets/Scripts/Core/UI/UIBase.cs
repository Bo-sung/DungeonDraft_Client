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

    /// <summary>?쒕꽕由?而댄룷?뚰듃 ?먮룞 ?좊떦 (?꾩옱 ?ㅻ툕?앺듃 ?곗꽑, ?먯떇? ?대쫫 留ㅼ묶)</summary>
    protected void AutoFill<T>(ref T component, string fieldName = "") where T : Component
    {
        if (component == null)
        {
            // 1. ?꾩옱 ?ㅻ툕?앺듃?먯꽌 李얘린 (?대쫫 ?곴??놁씠)
            if (TryGetComponent<T>(out component))
                return;

            // 2. ?먯떇?먯꽌 李얘린 (?꾨뱶紐낃낵 ?ㅻ툕?앺듃 ?대쫫??媛숈? 寃쎌슦留?
            if (!string.IsNullOrEmpty(fieldName))
            {
                var children = GetComponentsInChildren<T>();
                foreach (var child in children)
                {
                    if (child.gameObject.name == fieldName)
                    {
                        component = child;
                        DLog.Warning($"{fieldName} component is not assigned in {gameObject.name}, but found in children with matching name. Auto-assigning.");
                        return;
                    }
                }
            }

            // 李얠? 紐삵븳 寃쎌슦
            if (component == null && !string.IsNullOrEmpty(fieldName))
                DLog.Warning($"{fieldName} component could not be found in {gameObject.name} or its children with matching name.");
        }
    }
}

