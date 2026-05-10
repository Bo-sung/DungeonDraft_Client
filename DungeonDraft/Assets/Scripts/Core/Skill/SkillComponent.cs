using System.Collections.Generic;
using UnityEngine;

public class SkillComponent : MonoBehaviour
{
    private BaseEntity owner;
    private SkillContext ctx;

    [SerializeField] private List<SkillSlot> slots = new();
    private readonly float[] holdTimes = new float[4];

    private LayerMask targetLayer;

    private void Awake()
    {
        owner = GetComponent<BaseEntity>();
        // 소유자의 팀에 따라 타겟 레이어 자동 설정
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
        // 같은 스킬 보유 중이면 티어 업
        var existing = slots.Find(s => s.Data.skillId == data.skillId);
        if (existing != null)
        {
            if (existing.IsMaxTier)
            {
                DLog.Info($"[SkillComponent] {data.skillName} 티어 최대");
                return false;
            }

            // 패시브면 제거 후 재적용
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

        // 슬롯 가득 참
        if (slots.Count >= owner.SkillSlot)
        {
            DLog.Info($"[SkillComponent] 슬롯 가득 참");
            return false;
        }

        // 신규 추가
        var slot = new SkillSlot(data);
        slots.Add(slot);

        // 패시브 즉시 적용
        if (data.category == "Passive")
        {
            var executor = SkillExecutorFactory.Get(data.executorType);
            executor?.Apply(ctx, data, slot.CurrentTier);
        }

        DLog.Info($"[SkillComponent] {data.skillName} 추가 / 슬롯:{slots.Count}/{owner.SkillSlot}");
        return true;
    }

    public bool TryReplaceSkill(int slotIndex, SkillData newData)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count) return false;

        var old = slots[slotIndex];
        var oldExec = SkillExecutorFactory.Get(old.Data.executorType);

        // 패시브 제거
        if (old.Data.category == "Passive")
            oldExec?.Remove(ctx, old.Data, old.CurrentTier);

        // 새 슬롯
        var newSlot = new SkillSlot(newData);
        slots[slotIndex] = newSlot;

        // 패시브 적용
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
        DLog.Info($"[SkillComponent] OnSkillPressed called: slotIndex={slotIndex}, slotCount={slots.Count}");

        if (!IsValidSlot(slotIndex))
        {
            DLog.Warning($"[SkillComponent] Invalid slot: {slotIndex} (totalSlots: {slots.Count})");
            return;
        }

        var slot = slots[slotIndex];
        var executor = SkillExecutorFactory.Get(slot.Data.executorType);
        if (executor == null)
        {
            DLog.Error($"[SkillComponent] Executor not found for {slot.Data.executorType}");
            return;
        }

        DLog.Info($"[SkillComponent] Skill '{slot.Data.skillName}' pressed - Ready:{slot.IsReady}, Cooldown:{slot.CooldownRemaining:F1}s");

        // 쿨타임 체크
        if (!slot.IsReady)
        {
            DLog.Info($"[SkillComponent] {slot.Data.skillName} 쿨타임 중 / {slot.CooldownRemaining:F1}초");
            return;
        }

        // 마나 체크 (지속형은 누를 때 1회만)
        if (!owner.ConsumeMana(slot.Data.manaCost))
        {
            DLog.Info($"[SkillComponent] {slot.Data.skillName} 마나 부족 (cost:{slot.Data.manaCost})");
            return;
        }

        holdTimes[slotIndex] = 0f;

        // 즉발 / 차지형만 쿨타임 시작 (지속형은 종료 시)
        if (slot.Data.activeType != "Sustain")
            slot.StartCooldown();

        DLog.Info($"[SkillComponent] Executing {slot.Data.skillName} (tier:{slot.CurrentTier}, type:{slot.Data.activeType})");
        executor.OnPressed(ctx, slot.Data, slot.CurrentTier);
    }

    public void OnSkillHeld(int slotIndex, float holdTime)
    {
        if (!IsValidSlot(slotIndex)) return;

        var slot = slots[slotIndex];
        var executor = SkillExecutorFactory.Get(slot.Data.executorType);
        if (executor == null) return;

        // 지속형 마나 소모
        if (slot.Data.activeType == "Sustain")
        {
            float manaPerSec = slot.Data.GetFloat("manaPerSecond", 5f);
            if (!owner.ConsumeMana(manaPerSec * Time.fixedDeltaTime))
            {
                // 마나 부족 시 강제 종료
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

        var slot = slots[slotIndex];
        var executor = SkillExecutorFactory.Get(slot.Data.executorType);
        if (executor == null) return;

        executor.OnReleased(ctx, slot.Data, slot.CurrentTier, holdTime);

        // 지속형은 종료 시 쿨타임
        if (slot.Data.activeType == "Sustain")
            slot.StartCooldown();
    }

    // ── 쿨타임 업데이트 ───────────────────────

    private void Update()
    {
        foreach (var slot in slots)
            slot.UpdateCooldown(Time.deltaTime);
    }

    // ── 유틸 ──────────────────────────────────

    private bool IsValidSlot(int slotIndex)
        => slotIndex >= 0 && slotIndex < slots.Count
        && slots[slotIndex].Data.category == "Active";

    public SkillSlot GetSlot(int slotIndex)
        => IsValidSlot(slotIndex) ? slots[slotIndex] : null;

    public int SlotCount => slots.Count;
    public int MaxSlot => owner.SkillSlot;
    public IReadOnlyList<SkillSlot> Slots => slots;
}
