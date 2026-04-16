using UnityEngine;

[CreateAssetMenu(fileName = "EntityStatData", menuName = "DungeonDraft/Entity/EntityStatData")]
public class EntityStatData : ScriptableObject
{
    [Header("생존")]
    public float maxHp = 100f;
    public float hpRegenPerMin = 0f;

    [Header("전투")]
    public float attack = 10f;
    public float defense = 5f;

    [Header("기동")]
    public float moveSpeed = 5f;

    [Header("스태미너")]
    public float maxStamina = 3f;
    public float staminaRegenPerMin = 18f;

    [Header("마나")]
    public float maxMana = 100f;
    public float manaRegenPerMin = 10f;

    [Header("스킬 슬롯")]
    public int skillSlot = 2;
}
