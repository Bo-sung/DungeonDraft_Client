using UnityEngine;
using TMPro;

public class UIWeaponSelect : UIBase
{
    public class Data : IUIData
    {
        public WeaponData[] weapons;
    }

    [SerializeField]
    private TMP_Text titleText;
    [SerializeField]
    private UIElement_weaponListView weaponListView;
    [SerializeField]
    private Transform infoPanel;
    [SerializeField]
    private TMP_Text infoWeaponName;
    [SerializeField]
    private TMP_Text infoPrimaryDamage;
    [SerializeField]
    private TMP_Text infoSecondaryDamage;
    [SerializeField]
    private TMP_Text infoAttackSpeed;
    [SerializeField]
    private UIElement_button btnGameStart;
    [SerializeField]
    private UIElement_button btnBack;

    private WeaponData selectedWeapon;

    public override void Init(IUIData data = null)
    {
        base.Init(data);
        if (data is Data weaponData)
        {
            titleText.text = "무기 선택";
            weaponListView.SetItems(weaponData.weapons);
            weaponListView.onItemSelected += OnWeaponSelected;
            weaponListView.SelectFirst();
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
        weaponListView.ClearItems();
    }

    // ── 무기 선택 ──────────────────────────

    private void OnWeaponSelected(WeaponData weapon)
    {
        selectedWeapon = weapon;
        UpdateInfoPanel(weapon);

        // 선택한 무기에 해당하는 WeaponBase 찾아서 GameFlowManager에 알림
        var weaponBase = FindWeaponBase(weapon);
        if (weaponBase != null)
            GameFlowManager.Instance?.OnWeaponSelected(weaponBase);
    }

    private WeaponBase FindWeaponBase(WeaponData weaponData)
    {
        var allWeapons = FindObjectsByType<WeaponBase>(FindObjectsSortMode.None);
        foreach (var weapon in allWeapons)
        {
            if (weapon.Data == weaponData)
                return weapon;
        }
        return null;
    }

    // ── 정보 패널 갱신 ────────────────────

    private void UpdateInfoPanel(WeaponData weapon)
    {
        if (weapon == null) return;

        infoWeaponName.text = weapon.weaponName;
        infoPrimaryDamage.text = $"주공격 데미지: {weapon.primaryDamage}";
        infoSecondaryDamage.text = $"보조공격 데미지: {weapon.secondaryDamage}";
        infoAttackSpeed.text = $"공격 속도: {weapon.primaryDuration:F1}s";
    }

    // ── 이벤트 ────────────────────────────

    private void AddEvent()
    {
        if (GameFlowManager.Instance == null) return;
        btnGameStart.onClicked += GameFlowManager.Instance.OnWeaponSelectGameStartButtonClicked;
        btnBack.onClicked += GameFlowManager.Instance.OnWeaponSelectBackButtonClicked;
    }

    private void RemoveEvent()
    {
        if (GameFlowManager.Instance == null) return;
        btnGameStart.onClicked -= GameFlowManager.Instance.OnWeaponSelectGameStartButtonClicked;
        btnBack.onClicked -= GameFlowManager.Instance.OnWeaponSelectBackButtonClicked;
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref titleText, "titleText");
        AutoFill(ref weaponListView, "weaponListView");
        AutoFill(ref infoPanel, "infoPanel");
        AutoFill(ref infoWeaponName, "infoWeaponName");
        AutoFill(ref infoPrimaryDamage, "infoPrimaryDamage");
        AutoFill(ref infoSecondaryDamage, "infoSecondaryDamage");
        AutoFill(ref infoAttackSpeed, "infoAttackSpeed");
        AutoFill(ref btnGameStart, "btnGameStart");
        AutoFill(ref btnBack, "btnBack");
    }
}
