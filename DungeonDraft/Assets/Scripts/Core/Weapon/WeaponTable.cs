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

        DLog.Warning($"[WeaponTable] {weaponName}??李얠쓣 ???놁쓬");
        return null;
    }

    public WeaponData[] GetAllWeapons() => weapons;
}

