using UnityEngine;

public class UITitle : UIBase
{
    public class Data : IUIData
    {
        public string titleText;
    }

    [SerializeField]
    private TMPro.TMP_Text titleText;
    [SerializeField]
    private UIElement_button btnStart;
    [SerializeField]
    private UIElement_button btnSetting;
    [SerializeField]
    private UIElement_button btnExit;

    override public void Init(IUIData data = null)
    {
        base.Init(data);
        if (data is Data titleData)
        {
            titleText.text = titleData.titleText;
        }

        AddEvent();
    }

    public override void OnShow()
    {
        base.OnShow();
        AddEvent();
    }

    public override void OnHide()
    {
        base.OnHide();
        RemoveEvent();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        RemoveEvent();
    }

    private void AddEvent()
    {
        if (GameFlowManager.Instance == null) return;
        btnStart.onClicked += GameFlowManager.Instance.OnTitleStartButtonClicked;
        btnSetting.onClicked += GameFlowManager.Instance.OnTitleSettingButtonClicked;
        btnExit.onClicked += GameFlowManager.Instance.OnTitleExitButtonClicked;
    }

    private void RemoveEvent()
    {
        if (GameFlowManager.Instance == null) return;
        btnStart.onClicked -= GameFlowManager.Instance.OnTitleStartButtonClicked;
        btnSetting.onClicked -= GameFlowManager.Instance.OnTitleSettingButtonClicked;
        btnExit.onClicked -= GameFlowManager.Instance.OnTitleExitButtonClicked;
    }

    override protected void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref titleText, "titleText");
        AutoFill(ref btnStart, "btnStart");
        AutoFill(ref btnSetting, "btnSetting");
        AutoFill(ref btnExit, "btnExit");
    }
}
