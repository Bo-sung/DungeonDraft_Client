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

    /// <summary>?쒕꽕由?而댄룷?뚰듃 ?먮룞 ?좊떦</summary>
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
        DLog.Verbose($"[UIElement_button] Initialize called on {gameObject.name}");
        if (data is Data buttonData)
        {
            this.text.text = buttonData.btnText;
            DLog.Verbose($"[UIElement_button] Set text to {buttonData.btnText}");
        }
        base.Initialize(data);
    }

    protected override void AddEvent()
    {
        DLog.Verbose($"[UIElement_button] AddEvent called on {gameObject.name}, button={button}");
        if (button == null)
            DLog.Error($"[UIElement_button] Button is null on {gameObject.name}!");
        else
        {
            DLog.Verbose($"[UIElement_button] Button interactable={button.interactable}, gameObject active={gameObject.activeInHierarchy}");
            button.onClick.AddListener(OnClickedEvent);
        }
    }

    protected override void RemoveEvent()
    {
        button.onClick.RemoveListener(OnClickedEvent);
    }

    private void OnClickedEvent()
    {
        DLog.Verbose($"[UIElement_button] OnClickedEvent called on {gameObject.name}");
        onClicked?.Invoke();
    }

    public bool interactable
    {
        get => button != null && button.interactable;
        set { if (button != null) button.interactable = value; }
    }
}

