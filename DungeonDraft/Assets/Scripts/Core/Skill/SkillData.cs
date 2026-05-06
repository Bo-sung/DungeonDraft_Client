using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SkillData
{
    [Header("기본 정보")]
    public int skillId;
    public string skillName;
    public string description;
    public Sprite icon;          // 스킬 아이콘
    public string category;      // "Active" / "Passive"
    public string activeType;    // "Instant" / "Charge" / "Sustain"
    public string executorType;  // Executor 클래스명

    [Header("비용")]
    public float manaCost;
    public float cooldown;

    [Header("티어")]
    public int maxTier = 5;
    public float[] tierMultipliers = { 1f, 1.2f, 1.5f, 1.8f, 2.2f };

    [Header("파라미터")]
    public List<FloatParam> floatParams = new();
    public List<PrefabParam> prefabParams = new();
    public List<AudioClipParam> audioParams = new();

    // 파라미터 조회 헬퍼
    public float GetFloat(string key, float defaultVal = 0f)
    {
        var param = floatParams.Find(p => p.key == key);
        return param != null ? param.value : defaultVal;
    }

    public GameObject GetPrefab(string key)
    {
        var param = prefabParams.Find(p => p.key == key);
        return param?.value;
    }

    public AudioClip GetAudio(string key)
    {
        var param = audioParams.Find(p => p.key == key);
        return param?.value;
    }

    public float GetMultiplier(int tier)
        => tier > 0 && tier <= tierMultipliers.Length
            ? tierMultipliers[tier - 1] : 1f;
}

// 파라미터 래퍼 (인스펙터 직렬화용)
[System.Serializable] public class FloatParam { public string key; public float value; }
[System.Serializable] public class PrefabParam { public string key; public GameObject value; }
[System.Serializable] public class AudioClipParam { public string key; public AudioClip value; }
