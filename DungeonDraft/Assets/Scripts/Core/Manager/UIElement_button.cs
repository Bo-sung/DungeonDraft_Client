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

    /// <summary>제네릭 컴포넌트 자동 할당</summary>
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
                    Debug.LogWarning($"{name} component is not assigned in {gameObject.name}, but found in children. Auto-assigning.");
                }
            }
        }
    }
}
public class UIElement_button : UIElement_base
{
    public class Data : IUIElementData
    {
        public string btnText;
    }

    [SerializeField]
    private Button button;
    [SerializeField]
    private TMP_Text text;

    protected override void FillComponents()
    {
        AutoFill(ref button, "Button");
        AutoFill(ref text, "TMP_Text");
    }

    public System.Action onClicked;

    public override void Initialize(IUIElementData data)
    {
        Debug.Log($"[UIElement_button] Initialize called on {gameObject.name}");
        if (data is Data buttonData)
        {
            this.text.text = buttonData.btnText;
            Debug.Log($"[UIElement_button] Set text to {buttonData.btnText}");
        }
        base.Initialize(data);
    }

    protected override void AddEvent()
    {
        Debug.Log($"[UIElement_button] AddEvent called on {gameObject.name}, button={button}");
        if (button == null)
            Debug.LogError($"[UIElement_button] Button is null on {gameObject.name}!");
        else
        {
            Debug.Log($"[UIElement_button] Button interactable={button.interactable}, gameObject active={gameObject.activeInHierarchy}");
            button.onClick.AddListener(OnClickedEvent);
        }
    }

    protected override void RemoveEvent()
    {
        button.onClick.RemoveListener(OnClickedEvent);
    }

    private void OnClickedEvent()
    {
        Debug.Log($"[UIElement_button] OnClickedEvent called on {gameObject.name}");
        onClicked?.Invoke();
    }
}
