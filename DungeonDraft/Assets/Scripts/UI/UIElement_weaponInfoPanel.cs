using UnityEngine;
using TMPro;

public class UIElement_weaponInfoPanel : UIElement_base
{
    public class Data : IUIElementData
    {
        public WeaponData weaponData;
    }

    [SerializeField] private TMP_Text infoWeaponName;
    [SerializeField] private TMP_Text infoPrimaryDamage;
    [SerializeField] private TMP_Text infoSecondaryDamage;
    [SerializeField] private TMP_Text infoAttackSpeed;

    public override void Initialize(IUIElementData data)
    {
        if (data is Data infoData && infoData.weaponData != null)
            UpdateInfo(infoData.weaponData);
        base.Initialize(data);
    }

    public void UpdateInfo(WeaponData weapon)
    {
        if (weapon == null) return;
        infoWeaponName.text = weapon.weaponName;
        infoPrimaryDamage.text = $"주공격 데미지: {weapon.primaryDamage}";
        infoSecondaryDamage.text = $"보조공격 데미지: {weapon.secondaryDamage}";
        infoAttackSpeed.text = $"공격 속도: {weapon.primaryDuration:F1}s";
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref infoWeaponName, "infoWeaponName");
        AutoFill(ref infoPrimaryDamage, "infoPrimaryDamage");
        AutoFill(ref infoSecondaryDamage, "infoSecondaryDamage");
        AutoFill(ref infoAttackSpeed, "infoAttackSpeed");
    }
}
