using UnityEngine;
using System.Collections.Generic;
[System.Serializable]
public class Weapon 
{
    public WeaponTypes.Weapons weapon;
    public List<AudioClip> attackSound;
    public List<AudioClip> extraSounds;
}
