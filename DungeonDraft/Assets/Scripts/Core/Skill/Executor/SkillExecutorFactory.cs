using System.Collections.Generic;
using UnityEngine;

public static class SkillExecutorFactory
{
    private static readonly Dictionary<string, SkillExecutor> executors = new()
    {
        { "StatBuffExecutor", new StatBuffExecutor() },
        { "FireballExecutor", new FireballExecutor() },
        // BowExecutor 제거됨 (2026-05-06): 활 차지샷은 BowWeapon.SecondaryAttack으로 처리
    };

    public static SkillExecutor Get(string executorType)
    {
        if (executors.TryGetValue(executorType, out var executor))
            return executor;

        DLog.Warning($"[SkillExecutorFactory] {executorType} 없음");
        return null;
    }

    public static void Register(string executorType, SkillExecutor executor)
    {
        executors[executorType] = executor;
        DLog.Info($"[SkillExecutorFactory] {executorType} 등록");
    }
}
