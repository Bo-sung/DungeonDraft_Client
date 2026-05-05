using UnityEngine;

public class RewardSelectPresenter : UIRewardSelect.IPresenter
{
    private int selectedChoiceIndex = -1;
    private RewardSystem rewardSystem;

    public RewardSelectPresenter(RewardSystem rewardSystem)
    {
        this.rewardSystem = rewardSystem;
    }

    public void OnChoiceSelected(int choiceIndex)
    {
        selectedChoiceIndex = choiceIndex;
        DLog.Info($"[RewardSelectPresenter] 선택지 선택: {choiceIndex}");
    }

    public void OnChoiceRerolled(int choiceIndex)
    {
        DLog.Info($"[RewardSelectPresenter] 리롤: {choiceIndex}");
        rewardSystem.RerollChoice(choiceIndex);
    }

    public void OnConfirmClicked()
    {
        if (selectedChoiceIndex < 0)
        {
            DLog.Warning("[RewardSelectPresenter] 선택된 스킬이 없음");
            return;
        }

        DLog.Info($"[RewardSelectPresenter] 확정: {selectedChoiceIndex}");
        rewardSystem.SelectSkill(selectedChoiceIndex);
    }
}
