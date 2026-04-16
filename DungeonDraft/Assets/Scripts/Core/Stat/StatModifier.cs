
public class StatModifier
{
    public StatType StatType { get; }
    public float Value { get; }
    public ModifierType ModType { get; }
    public object Source { get; }

    // 지속시간 (-1이면 영구)
    public float Duration { get; }
    public float RemainingTime { get; private set; }
    public bool IsPermanent => Duration < 0f;
    public bool IsExpired => !IsPermanent && RemainingTime <= 0f;

    public StatModifier(StatType statType, float value, ModifierType modType,
        object source = null, float duration = -1f)
    {
        StatType = statType;
        Value = value;
        ModType = modType;
        Source = source;
        Duration = duration;
        RemainingTime = duration;
    }

    public void Tick(float deltaTime)
    {
        if (IsPermanent) return;
        RemainingTime -= deltaTime;
    }
}
