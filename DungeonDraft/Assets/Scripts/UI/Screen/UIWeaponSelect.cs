using TMPro;
using UnityEngine;

public class UIWeaponSelect : UIBase
{
    public interface IPresenter
    {
        void OnWeaponSelected(WeaponData weapon);
        void OnGameStartClicked();
        void OnBackClicked();
    }

    public class Data : IUIData
    {
        public WeaponData[] weapons;
        public IPresenter presenter;
    }

    [SerializeField]
    private TMP_Text titleText;
    [SerializeField]
    private UIElement_weaponListView weaponListView;
    [SerializeField]
    private UIElement_weaponInfoPanel weaponInfoPanel;
    [SerializeField]
    private UIElement_button btnGameStart;
    [SerializeField]
    private UIElement_button btnBack;

    private WeaponData selectedWeapon;
    private IPresenter presenter;

    public override void Init(IUIData data = null)
    {
        base.Init(data);

        weaponInfoPanel.Initialize(null);
        btnGameStart.Initialize(null);
        btnBack.Initialize(null);

        if (data is Data weaponData)
        {
            presenter = weaponData.presenter;
            titleText.text = "무기 선택";
            weaponListView.SetItems(weaponData.weapons);
            weaponListView.onItemSelected += OnWeaponSelected;
            weaponListView.SelectFirst();
        }

        // 기존 이벤트 지우고 재등록
        RemoveEvent();
        AddEvent();
    }

    public override void OnShow()
    {
        base.OnShow();
        RemoveEvent();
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
        weaponListView.ClearItems();
    }

    // ── 무기 선택 ──────────────────────────

    private void OnWeaponSelected(WeaponData weapon)
    {
        DLog.Info($"[UIWeaponSelect] OnWeaponSelected called with weapon={weapon.weaponName}");
        selectedWeapon = weapon;
        UpdateInfoPanel(weapon);
        presenter?.OnWeaponSelected(weapon);
    }

    // ── 정보 패널 갱신 ────────────────────

    private void UpdateInfoPanel(WeaponData weapon) => weaponInfoPanel.UpdateInfo(weapon);

    // ── 이벤트 ────────────────────────────

    private void AddEvent()
    {
        if (presenter == null) return;
        btnGameStart.onClicked += presenter.OnGameStartClicked;
        btnBack.onClicked      += presenter.OnBackClicked;
    }

    private void RemoveEvent()
    {
        if (presenter == null) return;
        btnGameStart.onClicked -= presenter.OnGameStartClicked;
        btnBack.onClicked      -= presenter.OnBackClicked;
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref titleText, "titleText");
        AutoFill(ref weaponListView, "weaponListView");
        AutoFill(ref weaponInfoPanel, "weaponInfoPanel");
        AutoFill(ref btnGameStart, "btnGameStart");
        AutoFill(ref btnBack, "btnBack");
    }
}
