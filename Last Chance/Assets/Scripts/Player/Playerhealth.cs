using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [Tooltip("Maximum player health.")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Damage Feedback")]
    [Tooltip("Full-screen UI Image (red) used for the damage flash.")]
    [SerializeField] private Image damageOverlay;

    [Tooltip("Overlay opacity at the moment of damage (0-1).")]
    [Range(0f, 1f)]
    [SerializeField] private float flashAlpha = 0.4f;

    [Tooltip("Seconds it takes the flash to fade out completely.")]
    [SerializeField] private float flashFadeTime = 0.4f;

    [Tooltip("AudioSource used to play hurt sounds.")]
    [SerializeField] private AudioSource hurtSource;

    [Tooltip("Hurt sounds. One is picked randomly on each hit.")]
    [SerializeField] private AudioClip[] hurtSounds;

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

    [SerializeField] private float currentHealth;
    private bool isDead;
    private float currentFlashAlpha;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        SetOverlayAlpha(0f);
    }

    private void Update()
    {
        UpdateDamageFlash();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0f);

        PlayHurtSound();
        ShowDamageFlash();

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    private void PlayHurtSound()
    {
        if (hurtSource == null || hurtSounds == null || hurtSounds.Length == 0)
            return;

        AudioClip clip = hurtSounds[Random.Range(0, hurtSounds.Length)];

        if (clip != null)
            hurtSource.PlayOneShot(clip);
    }

    // Instantly shows the red overlay; it then fades out in UpdateDamageFlash.
    private void ShowDamageFlash()
    {
        currentFlashAlpha = flashAlpha;
        SetOverlayAlpha(currentFlashAlpha);
    }

    private void UpdateDamageFlash()
    {
        if (damageOverlay == null || currentFlashAlpha <= 0f)
            return;

        float fadeSpeed = flashAlpha / Mathf.Max(flashFadeTime, 0.01f);

        currentFlashAlpha = Mathf.MoveTowards(currentFlashAlpha, 0f, fadeSpeed * Time.deltaTime);
        SetOverlayAlpha(currentFlashAlpha);
    }

    private void SetOverlayAlpha(float alpha)
    {
        if (damageOverlay == null)
            return;

        Color color = damageOverlay.color;
        color.a = alpha;
        damageOverlay.color = color;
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