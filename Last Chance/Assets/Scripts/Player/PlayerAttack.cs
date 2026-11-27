using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private WeaponTypes.Weapons weapon;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private float startTimeBetweenAttack;
    [SerializeField] private AudioSource attackSource;
    [SerializeField] private WeaponsConfig weaponsConfig;

    private float timeBetweenAttack;
    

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
        int randomNumber = -1;

        for (int i = 0; i < weaponsConfig.guns.Capacity; i++)
        {
            if(weaponsConfig.guns[i].weapon == weapon)
            {
                randomNumber = Random.Range(0, weaponsConfig.guns.Capacity + 1);

                if (weaponsConfig.guns[i].attackSound.Capacity > 0)
                {
                    attackSource.clip = weaponsConfig.guns[i].attackSound[randomNumber];
                    attackSource.Play();
                }
                
            }
        }
        
        if(randomNumber == -1)
        {
            for (int i = 0; i < weaponsConfig.meleeWeapons.Capacity; i++)
            {
                if (weaponsConfig.meleeWeapons[i].weapon == weapon)
                {
                    randomNumber = Random.Range(0, weaponsConfig.meleeWeapons.Capacity + 1);

                    if (weaponsConfig.meleeWeapons[i].attackSound.Capacity > 0)
                    {
                        attackSource.clip = weaponsConfig.meleeWeapons[i].attackSound[randomNumber];
                        attackSource.Play();
                    }
                }
            }
        }
    }


}
