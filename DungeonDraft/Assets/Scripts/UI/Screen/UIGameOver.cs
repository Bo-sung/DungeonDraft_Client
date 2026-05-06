using TMPro;
using UnityEngine;

public class UIGameOver : UIBase
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    public override void Init(IUIData data = null)
    {
        FillComponents();
        UpdateDisplay();
    }

    public override void OnShow()
    {
        base.OnShow();
        DLog.Info("[UIGameOver] 게임오버 화면 표시");
        // 필요시 추가 로직
    }

    private void UpdateDisplay()
    {
        if (titleText != null)
            titleText.text = "GAME OVER";
        if (descriptionText != null)
            descriptionText.text = "게임이 종료되었습니다";
    }

    protected override void FillComponents()
    {
        AutoFill(ref titleText, "titleText");
        AutoFill(ref descriptionText, "descriptionText");
    }
}
