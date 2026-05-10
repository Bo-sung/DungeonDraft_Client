using System.Collections.Generic;
using UnityEngine;

public static class SkillExecutorFactory
{
    private static readonly Dictionary<string, SkillExecutor> executors = new()
    {
        { "StatBuffExecutor",  new StatBuffExecutor() },
        { "PassiveExecutor",   new PassiveExecutor() },
        { "FireballExecutor",  new FireballExecutor() },
        { "IceBeamExecutor",   new IceBeamExecutor() },
        // IceBeam.asset의 executorType이 "SustainExecutor"로 설정되어 있어 임시 호환 유지
        // 장기 정답: IceBeam.asset의 executorType 필드를 "IceBeamExecutor"로 변경할 것
        { "SustainExecutor",   new IceBeamExecutor() },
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
