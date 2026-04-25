using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIElement_weaponCard : UIElement_base
{
    public class Data : IUIElementData
    {
        public WeaponData weaponData;
    }

    [SerializeField]
    private Button button;
    [SerializeField]
    private Image icon;
    [SerializeField]
    private TMP_Text weaponName;
    [SerializeField]
    private Transform selectedIndicator;

    private WeaponData weaponData;

    public System.Action<WeaponData> onSelected;

    public void Initialize(Data data)
    {
        if (data?.weaponData == null) return;

        weaponData = data.weaponData;
        weaponName.text = weaponData.weaponName;

        base.Initialize(null);
    }

    public void SetSelected(bool selected)
    {
        if (selectedIndicator != null)
            selectedIndicator.gameObject.SetActive(selected);
    }

    protected override void AddEvent()
    {
        button.onClick.AddListener(OnClicked);
    }

    protected override void RemoveEvent()
    {
        button.onClick.RemoveListener(OnClicked);
    }

    private void OnClicked()
    {
        onSelected?.Invoke(weaponData);
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref button, "button");
        AutoFill(ref icon, "icon");
        AutoFill(ref weaponName, "weaponName");
        AutoFill(ref selectedIndicator, "selectedIndicator");
    }
}
