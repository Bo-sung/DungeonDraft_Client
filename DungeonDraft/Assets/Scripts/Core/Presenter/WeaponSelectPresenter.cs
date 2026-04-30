using UnityEngine;
using UnityEngine.SceneManagement;

public class WeaponSelectPresenter : UIWeaponSelect.IPresenter
{
    private WeaponData selectedWeapon;
    GameFlowManager gameFlowManager;
    GameManager gameManager;
    UIManager uIManager;

    public WeaponSelectPresenter()
    {
        gameFlowManager = GameFlowManager.Instance;
        gameManager = GameManager.Instance;
        uIManager = UIManager.Instance;
    }

    public void OnWeaponSelected(WeaponData weapon) => selectedWeapon = weapon;

    public void OnGameStartClicked()
    {
        if (selectedWeapon == null)
        {
            Debug.LogWarning("[WeaponSelectPresenter] 무기가 선택되지 않음");
            return;
        }

        gameFlowManager.SetFlowState(GameFlowManager.FlowState.Game);
        gameManager.SetSelectedWeapon(selectedWeapon);
        uIManager.Hide(UIManager.UIType.WeaponSelect);
        SceneManager.LoadScene("TestScene");
    }

    public void OnBackClicked()
    {
        gameFlowManager.SetFlowState(GameFlowManager.FlowState.Title);
        uIManager.Hide(UIManager.UIType.WeaponSelect);
        uIManager.Show(UIManager.UIType.MainMenu, new UITitle.Data { titleText = "DungeonDraft", presenter = new TitlePresenter() });
    }
}
