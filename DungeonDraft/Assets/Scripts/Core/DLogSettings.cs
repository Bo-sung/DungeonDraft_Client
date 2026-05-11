using UnityEngine;

[CreateAssetMenu(fileName = "DLogSettings", menuName = "DungeonDraft/DLog Settings")]
public class DLogSettings : ScriptableObject
{
#if UNITY_EDITOR
    public LogLevel minLevel = LogLevel.Verbose;
#elif DEVELOPMENT_BUILD
    public LogLevel minLevel = LogLevel.Info;
#else
    public LogLevel minLevel = LogLevel.Error;
#endif

    // 스킬 테스트용 전용 필터. true 시 allowedPrefixes 중 하나로 시작하는 메시지만 출력한다.
    // alwaysShowErrors가 true이면 Error 레벨은 prefix 무관하게 항상 출력된다.
    public bool skillLogsOnly = false;
    public bool alwaysShowErrors = true;

    public string[] allowedPrefixes = new[]
    {
        "[Skill",                    // [SkillComponent], [SkillTable], [SkillExecutorFactory] 포괄
        "[FireballExecutor]",
        "[IceBeam]",
        "[PassiveExecutor]",
        "[StatBuffExecutor]",
        "[GroundEffectPool]",
        "[ProjectilePool]",
        "[RewardSystem]",
        "[UIRewardSelect]",
        "[RewardSelectPresenter]",
        "[UIHUD]",
    };
}
