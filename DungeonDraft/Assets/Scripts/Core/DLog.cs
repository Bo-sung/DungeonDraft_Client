using UnityEngine;

public enum LogLevel
{
    Verbose = 0,  // 입력 원시값, 타이머 세부값
    Info = 1,  // 초기화, 상태 전환, 장착/획득
    Combat = 2,  // 피격 수치, 공격 판정, 무기 시작/종료
    Warning = 3,  // 컴포넌트 미연결, 쿨타임/마나 부족
    Error = 4,  // null, 로드 실패, 필수 컴포넌트 누락
    Off = 5
}

public static class DLog
{
    private static DLogSettings _settings;

    private static LogLevel MinLevel
    {
        get
        {
            if (_settings == null)
            {
                _settings = Resources.Load<DLogSettings>("Settings/DLogSettings");
                if (_settings == null)
                {
#if UNITY_EDITOR
                    return LogLevel.Verbose;
#elif DEVELOPMENT_BUILD
                    return LogLevel.Info;
#else
                    return LogLevel.Error;
#endif
                }
            }
            return _settings.minLevel;
        }
    }

    public static void Verbose(string msg) => Write(LogLevel.Verbose, msg);
    public static void Info(string msg) => Write(LogLevel.Info, msg);
    public static void Combat(string msg) => Write(LogLevel.Combat, msg);
    public static void Warning(string msg) => Write(LogLevel.Warning, msg);
    public static void Error(string msg) => Write(LogLevel.Error, msg);

    private static void Write(LogLevel level, string msg)
    {
        if (level < MinLevel) return;

        if (_settings != null && _settings.skillLogsOnly)
        {
            bool passThrough = _settings.alwaysShowErrors && level == LogLevel.Error;
            if (!passThrough)
            {
                bool matched = false;
                foreach (var prefix in _settings.allowedPrefixes)
                {
                    if (!string.IsNullOrEmpty(prefix) && msg.StartsWith(prefix))
                    {
                        matched = true;
                        break;
                    }
                }
                if (!matched) return;
            }
        }

        switch (level)
        {
            case LogLevel.Verbose:
            case LogLevel.Info:
            case LogLevel.Combat:
                Debug.Log(msg);
                break;
            case LogLevel.Warning:
                Debug.LogWarning(msg);
                break;
            case LogLevel.Error:
                Debug.LogError(msg);
                break;
        }
    }
}
