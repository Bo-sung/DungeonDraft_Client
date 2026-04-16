using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillTable", menuName = "DungeonDraft/Skill/SkillTable")]
public class SkillTable : ScriptableObject
{
    [SerializeField] private List<SkillDataAsset> skills = new();

    private Dictionary<int, SkillData> table;
    private bool initialized;

    public void Initialize()
    {
        if (initialized) return;
        table = new();
        foreach (var asset in skills)
        {
            if (asset?.data == null) continue;
            table[asset.data.skillId] = asset.data;
        }
        initialized = true;
        Debug.Log($"[SkillTable] 초기화 완료 / 스킬 수: {table.Count}");
    }

    public SkillData GetSkill(int skillId)
    {
        if (!initialized) Initialize();
        return table.TryGetValue(skillId, out var data) ? data : null;
    }

    public List<SkillData> GetAllSkills()
    {
        if (!initialized) Initialize();
        return new List<SkillData>(table.Values);
    }

    // 카테고리별 조회
    public List<SkillData> GetByCategory(string category)
    {
        if (!initialized) Initialize();
        return new List<SkillData>(
            System.Linq.Enumerable.Where(table.Values, s => s.category == category));
    }
}
