using UnityEngine;
using UnityEngine.Rendering;

public class MeleeWeapomAttack : MonoBehaviour
{
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private float startTimeBetweenAttack;
    [SerializeField] private AudioSource attackSource;
    [SerializeField] private WeaponsSoundConfig weaponsSoundConfig;

    private float timeBetweenAttack;




    private WeaponTypes.Weapons weapon;

    private void Update()
    {
        if (timeBetweenAttack < 0)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                ToSmash();

                timeBetweenAttack = startTimeBetweenAttack;
            }
        }
        else
        {
            timeBetweenAttack -= Time.deltaTime;
        }
    }

    private void ToSmash()
    {
        playerAnimator.CrossFade($"{weapon}Attack", 0, 0);
        MakeRandomSound();
    }

    private void MakeRandomSound()
    {
        for (int i = 0; i < weaponsSoundConfig.weaponSound.Capacity; i++)
        {
            if (weaponsSoundConfig.weaponSound[i].weapon == weapon)
            {
                int randomNumber = Random.Range(0, weaponsSoundConfig.weaponSound.Capacity + 1);

                attackSource.clip = weaponsSoundConfig.weaponSound[i].attackSound[randomNumber];
                attackSource.Play();
            }
        }
    }


}
