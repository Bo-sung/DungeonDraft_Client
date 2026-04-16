using System.Collections.Generic;
using UnityEngine;

public static class SkillExecutorFactory
{
    private static readonly Dictionary<string, SkillExecutor> executors = new()
    {
        { "StatBuffExecutor", new StatBuffExecutor() },
        // 스킬 추가 시 여기에 등록
    };

    public static SkillExecutor Get(string executorType)
    {
        if (executors.TryGetValue(executorType, out var executor))
            return executor;

        Debug.LogWarning($"[SkillExecutorFactory] {executorType} 없음");
        return null;
    }

    public static void Register(string executorType, SkillExecutor executor)
    {
        executors[executorType] = executor;
        Debug.Log($"[SkillExecutorFactory] {executorType} 등록");
    }
}
