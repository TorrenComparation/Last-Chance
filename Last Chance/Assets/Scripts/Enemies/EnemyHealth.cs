using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float health;
    public void TakeDamage(float damage)
    {
        if(health > 0)
        {
            health -= damage;
        }
       
    }
}
