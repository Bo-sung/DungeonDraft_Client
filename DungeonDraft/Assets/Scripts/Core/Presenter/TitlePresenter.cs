using UnityEngine;

public class TitlePresenter : UITitle.IPresenter
{
    GameFlowManager gameFlowManager;
    UIManager uIManager;
    ResourceManager resourceManager;

    public TitlePresenter()
    {
        gameFlowManager = GameFlowManager.Instance;
        uIManager = UIManager.Instance;
        resourceManager = ResourceManager.Instance;
    }

    public void OnStartClicked()
    {
        var weaponTable = resourceManager.Table.GetWeaponTable();
        if (weaponTable == null)
        {
            Debug.LogError("[TitlePresenter] WeaponTable을 찾을 수 없음");
            return;
        }

        gameFlowManager.SetFlowState(GameFlowManager.FlowState.WeaponSelect);
        uIManager.Hide(UIManager.UIType.MainMenu);
        uIManager.Show(UIManager.UIType.WeaponSelect, new UIWeaponSelect.Data {
                weapons = weaponTable.GetAllWeapons(),
                presenter = new WeaponSelectPresenter()
            });
    }

    public void OnSettingClicked() => uIManager.Show(UIManager.UIType.Settings);

    public void OnExitClicked() => Application.Quit();
}
