using UnityEngine;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private WeaponTypes.Weapons weapon;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private float startTimeBetweenAttack;
    [SerializeField] private AudioSource attackSource;
    [SerializeField] private WeaponsConfig weaponsConfig;

    [Header("Range Attack")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float fireRange = 100f;
    [SerializeField] private LayerMask hitLayers;

    private float timeBetweenAttack;


    private void Update()
    {
        if (timeBetweenAttack > 0)
        {
            timeBetweenAttack -= Time.deltaTime;
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (weapon == WeaponTypes.Weapons.Gun)
            {
                ToFire();
            }
            else
            {
                ToSmash();
            }

            timeBetweenAttack = startTimeBetweenAttack;
        }
    }

    private void ToFire()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        MakeRandomSound();
        Debug.Log("Shot"); 

        if (Physics.Raycast(ray, out RaycastHit hit, fireRange, hitLayers))
        {
            
        }
    }

    private void ToSmash()
    {
        Debug.Log("Hit");

      //  playerAnimator.CrossFade($"{weapon}Attack", 0, 0);
        MakeRandomSound();
    }

    private void MakeRandomSound()
    {
        foreach (var gun in weaponsConfig.guns)
        {
            if (gun.weapon == weapon)
            {
                PlayRandomSound(gun.attackSound);
                return;
            }
        }

        foreach (var melee in weaponsConfig.meleeWeapons)
        {
            if (melee.weapon == weapon)
            {
                PlayRandomSound(melee.attackSound);
                return;
            }
        }

    }

    private void PlayRandomSound(List<AudioClip> sounds)
    {
        if (sounds == null || sounds.Count == 0)
            return;

        int randomNumber = Random.Range(0, sounds.Count);

        attackSource.clip = sounds[randomNumber];
        attackSource.Play();
    }
}
