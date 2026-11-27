using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponsSounds", menuName = "Configs/WeaponSoundsConfig")]
public class WeaponsConfig : ScriptableObject

{
    public List<Weapon> guns = new List<Weapon>();
    public List<Weapon> meleeWeapons = new List<Weapon>();
}
