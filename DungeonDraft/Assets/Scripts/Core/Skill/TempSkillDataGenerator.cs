using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 임시 스킬 데이터 생성기
///
/// 설명:
/// - 테스트용 스킬 데이터를 코드로 생성
/// - SkillTable에 추가하여 사용
/// - 실제 운영 시엔 ScriptableObject로 대체
///
/// 사용 예시:
/// var fireball = TempSkillDataGenerator.CreateFireball();
/// var bow = TempSkillDataGenerator.CreateBowAttack();
/// </summary>
public static class TempSkillDataGenerator
{
    // ===== Instant Skills =====

    /// <summary>화염탄 스킬</summary>
    public static SkillData CreateFireball()
    {
        var data = new SkillData
        {
            skillId = 1001,
            skillName = "Fireball",
            description = "범위 화염 공격 - 범위 내 모든 적에게 피해",
            category = "Active",
            activeType = "Instant",
            executorType = "FireballExecutor",
            manaCost = 20,
            cooldown = 3f,
            maxTier = 5,
            tierMultipliers = new[] { 1f, 1.2f, 1.5f, 1.8f, 2.2f }
        };

        // 파라미터 설정
        data.floatParams = new List<FloatParam>
        {
            new() { key = "damage", value = 20f },      // 기본 피해
            new() { key = "speed", value = 15f },       // 발사체 속도
            new() { key = "radius", value = 3f },       // 범위
            new() { key = "lifetime", value = 5f }      // 생명시간
        };

        return data;
    }

    // ===== Charge Skills =====

    /// <summary>활 기본공격</summary>
    public static SkillData CreateBowAttack()
    {
        var data = new SkillData
        {
            skillId = 2001,
            skillName = "Bow Attack",
            description = "화살 발사 - 차지 시간에 따라 속도 증가",
            category = "Active",
            activeType = "Charge",
            executorType = "BowExecutor",
            manaCost = 5,
            cooldown = 1f,
            maxTier = 3,
            tierMultipliers = new[] { 1f, 1.3f, 1.6f }
        };

        // 파라미터 설정
        data.floatParams = new List<FloatParam>
        {
            new() { key = "damage", value = 10f },      // 기본 피해
            new() { key = "speed", value = 15f },       // 기본 속도
            new() { key = "maxChargeTime", value = 1.5f }, // 최대 차지 시간
            new() { key = "lifetime", value = 10f }     // 화살 생명시간
        };

        return data;
    }

    /// <summary>냉동 빔 (지속 스킬)</summary>
    public static SkillData CreateIceBeam()
    {
        var data = new SkillData
        {
            skillId = 3001,
            skillName = "Ice Beam",
            description = "냉동 빔 - 지속 범위 피해",
            category = "Active",
            activeType = "Sustain",
            executorType = "SustainExecutor",
            manaCost = 30,
            cooldown = 5f,
            maxTier = 5,
            tierMultipliers = new[] { 1f, 1.2f, 1.5f, 1.8f, 2.2f }
        };

        data.floatParams = new List<FloatParam>
        {
            new() { key = "damage", value = 5f },       // 초당 피해
            new() { key = "radius", value = 5f },       // 범위
            new() { key = "manaPerSecond", value = 10f } // 초당 마나 소모
        };

        return data;
    }

    // ===== Utility =====

    /// <summary>모든 테스트 스킬 반환</summary>
    public static List<SkillData> GetAllTempSkills()
    {
        return new List<SkillData>
        {
            CreateFireball(),
            CreateBowAttack(),
            CreateIceBeam()
        };
    }

    /// <summary>스킬 정보 로깅 (디버깅용)</summary>
    public static void LogSkillInfo(SkillData data)
    {
        Debug.Log($"[SkillData] {data.skillName} (ID: {data.skillId})\n" +
                  $"  Type: {data.activeType}\n" +
                  $"  Executor: {data.executorType}\n" +
                  $"  ManaCost: {data.manaCost}, Cooldown: {data.cooldown}s\n" +
                  $"  Params: {data.floatParams.Count} floats");
    }
}
