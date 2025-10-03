using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] protected int maxHealth = 3;
    [SerializeField] protected int damage = 1;
    [SerializeField] protected int scoreValue = 10;

    protected int currentHealth;
    protected SpriteRenderer spriteRenderer;
    protected Rigidbody2D rb;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Flash effect when hit
            StartCoroutine(FlashEffect());
        }
    }

    protected virtual void Die()
    {
        // Add score
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }

        // Play death sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("EnemyDeath");
        }

        // Destroy enemy
        Destroy(gameObject);
    }

    protected System.Collections.IEnumerator FlashEffect()
    {
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        // Take damage from player projectiles
        if (other.CompareTag("PlayerProjectile"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
    }
}
