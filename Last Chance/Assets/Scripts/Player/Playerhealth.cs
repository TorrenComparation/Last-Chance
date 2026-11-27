using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CharacterController))]
public class Playerhealth : MonoBehaviour
{
    [Header("Health")]
    [Tooltip("Maximum player health.")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Death")]
    [Tooltip("Animator trigger used to play the death animation.")]
    [SerializeField] private string deathTrigger = "Death";

    [Tooltip("Components disabled when the player dies.")]
    [SerializeField] private Behaviour[] controlsToDisable;

    [Tooltip("Invoked once when the player dies.")]
    [SerializeField] private UnityEvent onDeath = new UnityEvent();

    [SerializeField] private CharacterController controller;
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovement playerMovement;

    private float currentHealth;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake() => currentHealth = maxHealth;
    

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0f);

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // Stop player movement.
        if (playerMovement != null)
            playerMovement.enabled = false;

        // Disable other assigned control scripts.
        if (controlsToDisable != null)
        {
            foreach (Behaviour control in controlsToDisable)
            {
                if (control != null && control != this)
                    control.enabled = false;
            }
        }

        // Stop CharacterController movement.
        if (controller != null)
            controller.enabled = false;

        // Play the death animation.
        if (animator != null && !string.IsNullOrEmpty(deathTrigger))
            animator.SetTrigger(deathTrigger);

        onDeath?.Invoke();
    }
}