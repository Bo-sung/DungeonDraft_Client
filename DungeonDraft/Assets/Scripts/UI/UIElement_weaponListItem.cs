using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class UIElement_weaponListItem : UIElement_listItem<WeaponData>
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text weaponName;
    [SerializeField] private Transform selectedIndicator;

    protected override void OnBind(WeaponData data) => weaponName.text = data.weaponName;

    public override void SetSelected(bool selected)
    {
        if (selectedIndicator != null)
            selectedIndicator.gameObject.SetActive(selected);
    }

    protected override void AddEvent() => button.onClick.AddListener(NotifySelected);
    protected override void RemoveEvent() => button.onClick.RemoveListener(NotifySelected);

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref button, "button");
        AutoFill(ref icon, "icon");
        AutoFill(ref weaponName, "weaponName");
        AutoFill(ref selectedIndicator, "selectedIndicator");
    }
}
