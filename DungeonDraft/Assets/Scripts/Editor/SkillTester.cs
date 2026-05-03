using UnityEngine;

public class SkillTester : MonoBehaviour
{
    [SerializeField] private SkillComponent skillComponent;
    [SerializeField] private SkillDataAsset[] testSkills;

    private void Start()
    {
        if (skillComponent == null)
        {
            DLog.Warning("[SkillTester] SkillComponent 없음");
            return;
        }

        foreach (var asset in testSkills)
        {
            if (asset?.data == null) continue;
            bool result = skillComponent.TryAddSkill(asset.data);
            DLog.Info($"[SkillTester] {asset.data.skillName} 추가 {(result ? "성공" : "실패")}");
        }
    }
}
