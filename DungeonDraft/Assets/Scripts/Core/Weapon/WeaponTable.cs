using UnityEngine;

[CreateAssetMenu(fileName = "WeaponTable", menuName = "DungeonDraft/Weapon/WeaponTable")]
public class WeaponTable : ScriptableObject
{
    [SerializeField] private WeaponData[] weapons = new WeaponData[0];

    public WeaponData[] GetAllWeapons() => weapons;
}
