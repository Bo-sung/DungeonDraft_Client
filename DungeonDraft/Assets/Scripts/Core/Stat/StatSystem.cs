using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StatSystem
{
    private readonly Dictionary<StatType, float> baseStats = new();
    private readonly List<StatModifier> modifiers = new();
    private readonly Dictionary<StatType, float> finalStats = new();

    private bool isDirty = true;

    // ── 기초 스탯 ─────────────────────────────

    public void SetBaseStat(StatType type, float value)
    {
        baseStats[type] = value;
        isDirty = true;
    }

    // ── 수정자 추가/제거 ──────────────────────

    public void AddModifier(StatModifier modifier)
    {
        modifiers.Add(modifier);
        isDirty = true;
    }

    public void RemoveModifier(StatModifier modifier)
    {
        modifiers.Remove(modifier);
        isDirty = true;
    }

    public void RemoveModifiersBySource(object source)
    {
        modifiers.RemoveAll(m => m.Source == source);
        isDirty = true;
    }

    // ── 틱 업데이트 (만료 수정자 제거) ────────

    public void UpdateModifiers(float deltaTime)
    {
        bool removed = false;

        foreach (var modifier in modifiers)
            modifier.Tick(deltaTime);

        int before = modifiers.Count;
        modifiers.RemoveAll(m => m.IsExpired);

        if (modifiers.Count != before)
        {
            isDirty = true;
            Debug.Log($"[StatSystem] 만료 수정자 {before - modifiers.Count}개 제거");
        }
    }

    // ── 최종 스탯 계산 ────────────────────────

    public float GetStat(StatType type)
    {
        if (isDirty) RecalculateAll();
        return finalStats.TryGetValue(type, out float value) ? value : 0f;
    }

    private void RecalculateAll()
    {
        finalStats.Clear();
        foreach (StatType type in System.Enum.GetValues(typeof(StatType)))
            finalStats[type] = Calculate(type);
        isDirty = false;
    }

    private float Calculate(StatType type)
    {
        float baseValue = baseStats.TryGetValue(type, out float b) ? b : 0f;

        float flatSum = modifiers
            .Where(m => m.StatType == type && m.ModType == ModifierType.Flat)
            .Sum(m => m.Value);

        float percentSum = modifiers
            .Where(m => m.StatType == type && m.ModType == ModifierType.Percent)
            .Sum(m => m.Value);

        return (baseValue + flatSum) * (1f + percentSum);
    }
}
