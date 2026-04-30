using UnityEngine;

public class UITitle : UIBase
{
    public interface IPresenter
    {
        void OnStartClicked();
        void OnSettingClicked();
        void OnExitClicked();
    }

    public class Data : IUIData
    {
        public string titleText;
        public IPresenter presenter;
    }

    [SerializeField]
    private TMPro.TMP_Text titleText;
    [SerializeField]
    private UIElement_button btnStart;
    [SerializeField]
    private UIElement_button btnSetting;
    [SerializeField]
    private UIElement_button btnExit;

    private IPresenter presenter;

    override public void Init(IUIData data = null)
    {
        base.Init(data);
        if (data is Data titleData)
        {
            presenter = titleData.presenter;
            titleText.text = titleData.titleText;
        }

        btnStart.Initialize(new UIElement_button.Data { btnText = "게임 시작" });
        btnSetting.Initialize(new UIElement_button.Data { btnText = "설정" });
        btnExit.Initialize(new UIElement_button.Data { btnText = "종료" });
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
        if (presenter == null) return;
        btnStart.onClicked   -= presenter.OnStartClicked;
        btnSetting.onClicked -= presenter.OnSettingClicked;
        btnExit.onClicked    -= presenter.OnExitClicked;
        btnStart.onClicked   += presenter.OnStartClicked;
        btnSetting.onClicked += presenter.OnSettingClicked;
        btnExit.onClicked    += presenter.OnExitClicked;
    }

    private void RemoveEvent()
    {
        if (presenter == null) return;
        btnStart.onClicked   -= presenter.OnStartClicked;
        btnSetting.onClicked -= presenter.OnSettingClicked;
        btnExit.onClicked    -= presenter.OnExitClicked;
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
