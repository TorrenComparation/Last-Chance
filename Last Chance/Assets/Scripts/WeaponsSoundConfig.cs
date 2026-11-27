using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponsSounds", menuName = "Configs/WeaponSoundsConfig")]
public class WeaponsSoundConfig : ScriptableObject

{
    public List<WeaponSounds> weaponSound = new List<WeaponSounds>();
}
