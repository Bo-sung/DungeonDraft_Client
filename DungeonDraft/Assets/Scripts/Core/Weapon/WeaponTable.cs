using UnityEngine;

[CreateAssetMenu(fileName = "WeaponTable", menuName = "DungeonDraft/Weapon/WeaponTable")]
public class WeaponTable : ScriptableObject
{
    [SerializeField] private WeaponData[] weapons = new WeaponData[0];

    public WeaponData GetWeapon(string weaponName)
    {
        foreach (var weapon in weapons)
        {
            if (weapon != null && weapon.weaponName == weaponName)
                return weapon;
        }

        Debug.LogWarning($"[WeaponTable] {weaponName}을 찾을 수 없음");
        return null;
    }

    public WeaponData[] GetAllWeapons() => weapons;
}
