using System.Collections.Generic;
using UnityEngine;

public class SkillComponent : MonoBehaviour
{
    private BaseEntity owner;
    private SkillContext ctx;

    [SerializeField] private List<SkillSlot> activeSlots = new();
    private readonly List<SkillSlot> passiveSlots = new();
    private readonly float[] holdTimes = new float[4];

    private LayerMask targetLayer;

    private void Awake()
    {
        owner = GetComponent<BaseEntity>();
        targetLayer = GameConstants.GetTargetLayerForOwner(gameObject.layer);
    }

    private void Start()
    {
        ctx = new SkillContext
        {
            Owner = owner,
            SpawnPoint = owner.transform,
            StatSystem = owner.StatSystem,
            TargetLayer = targetLayer,
            EffectPlayer = GetComponent<EffectPlayer>()
        };
    }

    // ── 슬롯 관리 ─────────────────────────────

    public bool TryAddSkill(SkillData data)
    {
        // 같은 스킬 보유 중이면 티어 업 (Active/Passive 목록 모두 검색)
        var existing = activeSlots.Find(s => s.Data.skillId == data.skillId)
                    ?? passiveSlots.Find(s => s.Data.skillId == data.skillId);
        if (existing != null)
        {
            if (existing.IsMaxTier)
            {
                DLog.Info($"[SkillComponent] {data.skillName} 티어 최대");
                return false;
            }

            if (data.category == "Passive")
            {
                var executor = SkillExecutorFactory.Get(data.executorType);
                executor?.Remove(ctx, data, existing.CurrentTier);
            }

            existing.TierUp();

            if (data.category == "Passive")
            {
                var executor = SkillExecutorFactory.Get(data.executorType);
                executor?.Apply(ctx, data, existing.CurrentTier);
            }

            DLog.Info($"[SkillComponent] {data.skillName} 티어 업 → {existing.CurrentTier}");
            return true;
        }

        // 패시브 신규: 슬롯 제한 없이 추가 후 즉시 적용
        if (data.category == "Passive")
        {
            var slot = new SkillSlot(data);
            passiveSlots.Add(slot);

            var executor = SkillExecutorFactory.Get(data.executorType);
            executor?.Apply(ctx, data, slot.CurrentTier);

            DLog.Info($"[SkillComponent] {data.skillName} 패시브 추가 / 패시브:{passiveSlots.Count}");
            return true;
        }

        // 액티브 신규: 슬롯 제한 확인
        if (activeSlots.Count >= owner.SkillSlot)
        {
            DLog.Info($"[SkillComponent] 슬롯 가득 참");
            return false;
        }

        var newSlot = new SkillSlot(data);
        activeSlots.Add(newSlot);

        DLog.Info($"[SkillComponent] {data.skillName} 추가 / 슬롯:{activeSlots.Count}/{owner.SkillSlot}");
        return true;
    }

    public bool TryReplaceSkill(int slotIndex, SkillData newData)
    {
        if (slotIndex < 0 || slotIndex >= activeSlots.Count) return false;

        var old = activeSlots[slotIndex];
        var oldExec = SkillExecutorFactory.Get(old.Data.executorType);

        if (old.Data.category == "Passive")
            oldExec?.Remove(ctx, old.Data, old.CurrentTier);

        var newSlot = new SkillSlot(newData);
        activeSlots[slotIndex] = newSlot;

        if (newData.category == "Passive")
        {
            var newExec = SkillExecutorFactory.Get(newData.executorType);
            newExec?.Apply(ctx, newData, newSlot.CurrentTier);
        }

        DLog.Info($"[SkillComponent] 슬롯{slotIndex} 교체 / {old.Data.skillName} → {newData.skillName}");
        return true;
    }

    // ── 스킬 실행 ─────────────────────────────

    public void OnSkillPressed(int slotIndex)
    {
        DLog.Info($"[SkillComponent] OnSkillPressed called: slotIndex={slotIndex}, slotCount={activeSlots.Count}");

        if (!IsValidSlot(slotIndex))
        {
            DLog.Warning($"[SkillComponent] Invalid slot: {slotIndex} (totalSlots: {activeSlots.Count})");
            return;
        }

        var slot = activeSlots[slotIndex];
        var executor = SkillExecutorFactory.Get(slot.Data.executorType);
        if (executor == null)
        {
            DLog.Error($"[SkillComponent] Executor not found for {slot.Data.executorType}");
            return;
        }

        DLog.Info($"[SkillComponent] Skill '{slot.Data.skillName}' pressed - Ready:{slot.IsReady}, Cooldown:{slot.CooldownRemaining:F1}s");

        if (!slot.IsReady)
        {
            DLog.Info($"[SkillComponent] {slot.Data.skillName} 쿨타임 중 / {slot.CooldownRemaining:F1}초");
            return;
        }

        if (!owner.ConsumeMana(slot.Data.manaCost))
        {
            DLog.Info($"[SkillComponent] {slot.Data.skillName} 마나 부족 (cost:{slot.Data.manaCost})");
            return;
        }

        holdTimes[slotIndex] = 0f;

        if (slot.Data.activeType != "Sustain")
            slot.StartCooldown();

        DLog.Info($"[SkillComponent] Executing {slot.Data.skillName} (tier:{slot.CurrentTier}, type:{slot.Data.activeType})");
        executor.OnPressed(ctx, slot.Data, slot.CurrentTier);
    }

    public void OnSkillHeld(int slotIndex, float holdTime)
    {
        if (!IsValidSlot(slotIndex)) return;

        var slot = activeSlots[slotIndex];
        var executor = SkillExecutorFactory.Get(slot.Data.executorType);
        if (executor == null) return;

        if (slot.Data.activeType == "Sustain")
        {
            float manaPerSec = slot.Data.GetFloat("manaPerSecond", 5f);
            if (!owner.ConsumeMana(manaPerSec * Time.fixedDeltaTime))
            {
                executor.OnReleased(ctx, slot.Data, slot.CurrentTier, holdTime);
                slot.StartCooldown();
                return;
            }
        }

        executor.OnHeld(ctx, slot.Data, slot.CurrentTier, holdTime);
    }

    public void OnSkillReleased(int slotIndex, float holdTime)
    {
        if (!IsValidSlot(slotIndex)) return;

        var slot = activeSlots[slotIndex];
        var executor = SkillExecutorFactory.Get(slot.Data.executorType);
        if (executor == null) return;

        executor.OnReleased(ctx, slot.Data, slot.CurrentTier, holdTime);

        if (slot.Data.activeType == "Sustain")
            slot.StartCooldown();
    }

    // ── 쿨타임 업데이트 ───────────────────────

    private void Update()
    {
        foreach (var slot in activeSlots)
            slot.UpdateCooldown(Time.deltaTime);
    }

    // ── 유틸 ──────────────────────────────────

    private bool IsValidSlot(int slotIndex)
        => slotIndex >= 0 && slotIndex < activeSlots.Count;

    public SkillSlot GetSlot(int slotIndex)
        => IsValidSlot(slotIndex) ? activeSlots[slotIndex] : null;

    public int SlotCount => activeSlots.Count;
    public int MaxSlot => owner.SkillSlot;

    /// <summary>액티브 슬롯 목록. 핫바 인덱스 접근에 사용한다.</summary>
    public IReadOnlyList<SkillSlot> Slots => activeSlots;

    /// <summary>패시브 슬롯 목록. 패시브 UI 표시에 사용한다.</summary>
    public IReadOnlyList<SkillSlot> PassiveSlots => passiveSlots;
}
