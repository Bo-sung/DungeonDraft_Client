[System.Serializable]
public class SkillSlot
{
    public SkillData Data { get; }
    public int CurrentTier { get; private set; }
    public bool IsMaxTier => CurrentTier >= Data.maxTier;

    private float cooldownTimer;
    public bool IsReady => cooldownTimer <= 0f;
    public float CooldownRemaining => cooldownTimer;
    public float CooldownRatio => Data.cooldown > 0f
        ? cooldownTimer / Data.cooldown : 0f;

    public SkillSlot(SkillData data)
    {
        Data = data;
        CurrentTier = 1;
    }

    public void UpdateCooldown(float deltaTime)
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= deltaTime;
    }

    public void StartCooldown()
        => cooldownTimer = Data.cooldown;

    public bool TierUp()
    {
        if (IsMaxTier) return false;
        CurrentTier++;
        return true;
    }
}
