using System.Collections.Generic;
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
    private Transform weaponListPanel;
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
    private UIElement_weaponCard weaponCardPrefab;
    [SerializeField]
    private UIElement_button btnGameStart;
    [SerializeField]
    private UIElement_button btnBack;

    private List<UIElement_weaponCard> cards = new();
    private WeaponData selectedWeapon;

    public override void Init(IUIData data = null)
    {
        base.Init(data);
        if (data is Data weaponData)
        {
            titleText.text = "무기 선택";
            CreateWeaponCards(weaponData.weapons);

            // 첫 번째 무기 선택
            if (weaponData.weapons.Length > 0)
            {
                SelectWeapon(weaponData.weapons[0]);
                cards[0].SetSelected(true);
            }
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
        ClearWeaponCards();
    }

    // ── 무기 카드 생성 ────────────────────

    private void CreateWeaponCards(WeaponData[] weapons)
    {
        ClearWeaponCards();

        foreach (var weapon in weapons)
        {
            var card = Instantiate(weaponCardPrefab, weaponListPanel);
            var cardData = new UIElement_weaponCard.Data { weaponData = weapon };
            card.Initialize(cardData);
            card.onSelected += OnCardSelected;
            cards.Add(card);
        }
    }

    private void ClearWeaponCards()
    {
        foreach (var card in cards)
        {
            card.onSelected -= OnCardSelected;
            Destroy(card.gameObject);
        }
        cards.Clear();
    }

    // ── 무기 선택 ──────────────────────────

    private void OnCardSelected(WeaponData weapon)
    {
        SelectWeapon(weapon);

        // 카드 선택 표시 갱신
        foreach (var card in cards)
        {
            card.SetSelected(card.gameObject.name.Contains(weapon.weaponName));
        }
    }

    private void SelectWeapon(WeaponData weapon)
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
        AutoFill(ref weaponListPanel, "weaponListPanel");
        AutoFill(ref infoPanel, "infoPanel");
        AutoFill(ref infoWeaponName, "infoWeaponName");
        AutoFill(ref infoPrimaryDamage, "infoPrimaryDamage");
        AutoFill(ref infoSecondaryDamage, "infoSecondaryDamage");
        AutoFill(ref infoAttackSpeed, "infoAttackSpeed");
        AutoFill(ref weaponCardPrefab, "weaponCardPrefab");
        AutoFill(ref btnGameStart, "btnGameStart");
        AutoFill(ref btnBack, "btnBack");
    }
}
