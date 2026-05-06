using UnityEngine;

/// <summary>
/// 적 데이터 (EntityStatData + WeaponData)
///
/// 역할:
/// - 적 소환 시 필요한 모든 정보 통합
/// - 이름, 스탯, 무기 포함
/// </summary>
[System.Serializable]
public class Enemy
{
    [SerializeField] public int enemyId;
    [SerializeField] public string enemyName;
    [SerializeField] public EntityStatData entityStatData;
    [SerializeField] public WeaponData weaponData;
    [SerializeField] public MinionEntity minionPrefab;

    public Enemy(int id, string name, EntityStatData stats, WeaponData weapon, MinionEntity prefab = null)
    {
        this.enemyId = id;
        this.enemyName = name;
        this.entityStatData = stats;
        this.weaponData = weapon;
        this.minionPrefab = prefab;
    }
}
