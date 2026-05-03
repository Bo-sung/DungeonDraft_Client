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
}
