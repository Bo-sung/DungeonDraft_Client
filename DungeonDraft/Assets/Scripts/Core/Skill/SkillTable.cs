using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillTable", menuName = "DungeonDraft/Skill/SkillTable")]
public class SkillTable : ScriptableObject
{
    [SerializeField] private List<SkillDataAsset> skills = new();

    private Dictionary<int, SkillData> table;

    public void Initialize()
    {
        if (table != null) return;
        table = new();
        foreach (var asset in skills)
        {
            if (asset?.data == null) continue;
            table[asset.data.skillId] = asset.data;
        }
        DLog.Info($"[SkillTable] 초기화 완료 / 스킬 수: {table.Count}");
    }

    public SkillData GetSkill(int skillId)
    {
        if (table == null)
            Initialize();
        return table?.TryGetValue(skillId, out var data) == true ? data : null;
    }

    public List<SkillData> GetAllSkills()
    {
        if (table == null)
            Initialize();
        return table != null ? new List<SkillData>(table.Values) : new List<SkillData>();
    }

    // 카테고리별 조회
    public List<SkillData> GetByCategory(string category)
    {
        if (table == null)
            Initialize();

        if (table == null)
        {
            DLog.Error($"[SkillTable] table이 null입니다");
            return new List<SkillData>();
        }

        var result = new List<SkillData>();
        foreach (var skill in table.Values)
        {
            if (skill != null && skill.category == category)
                result.Add(skill);
        }

        DLog.Verbose($"[SkillTable] GetByCategory({category}) = {result.Count}개");
        return result;
    }
}
