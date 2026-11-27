using UnityEngine;

public class DistanceWeaponAttack : MonoBehaviour
{
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private float startTimeBetweenAttack;
    [SerializeField] private AudioSource attackSource;
    [SerializeField] private WeaponsSoundConfig weaponsSoundConfig;
    private float timeBetweenAttack;
    private WeaponTypes.Weapons weapon;
    void Start()
    {

    }

    private void Update()
    {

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
