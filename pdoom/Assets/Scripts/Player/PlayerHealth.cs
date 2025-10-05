using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnerabilityDuration = 1.5f;

    private int currentHealth;
    private bool isInvulnerable;
    private SpriteRenderer spriteRenderer;

    // Events
    public delegate void HealthChangedDelegate(int currentHealth, int maxHealth);
    public event HealthChangedDelegate OnHealthChanged;

    public delegate void PlayerDeathDelegate();
    public event PlayerDeathDelegate OnPlayerDeath;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
    }

    private void Start()
    {
        // Notify UI of initial health
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        // Notify UI
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // Play damage sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("PlayerDamage");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        // Flashing effect
        while (elapsed < invulnerabilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        spriteRenderer.enabled = true;
        isInvulnerable = false;
    }

    private void Die()
    {
        // Play death sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("PlayerDeath");
        }

        // Notify GameManager
        OnPlayerDeath?.Invoke();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }

        // Disable player
        gameObject.SetActive(false);
    }

    private void Respawn()
    {
        // Reset health
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // Get checkpoint position
        Vector3 respawnPosition = Vector3.zero;
        
        Checkpoint activeCheckpoint = FindObjectOfType<Checkpoint>();
        if (activeCheckpoint != null && activeCheckpoint.IsActivated())
        {
            respawnPosition = activeCheckpoint.transform.position;
        }

        // Move player to respawn position
        transform.position = respawnPosition;

        // Reset velocity
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Brief invulnerability after respawn
        StartCoroutine(InvulnerabilityCoroutine());
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void SetInvulnerable(bool invulnerable)
    {
        isInvulnerable = invulnerable;
    }

    public bool IsInvulnerable()
    {
        return isInvulnerable;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Take damage from enemies
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }
}
