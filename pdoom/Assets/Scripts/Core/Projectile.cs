using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 5f;

    private Vector2 direction;
    private float speed;
    private string targetTag;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(float directionX, float projectileSpeed, string target)
    {
        direction = new Vector2(directionX, 0).normalized;
        speed = projectileSpeed;
        targetTag = target;
        
        // Destroy after lifetime
        Destroy(gameObject, lifetime);
    }

    public void Initialize(Vector2 dir, float projectileSpeed, string target)
    {
        direction = dir.normalized;
        speed = projectileSpeed;
        targetTag = target;
        
        // Rotate projectile to face direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        
        // Destroy after lifetime
        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Hit target
        if (other.CompareTag(targetTag))
        {
            // Deal damage to player
            if (targetTag == "Player")
            {
                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
            }
            // Deal damage to enemy
            else if (targetTag == "Enemy")
            {
                Enemy enemy = other.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
            
            Destroy(gameObject);
        }
        // Hit ground or obstacle
        else if (other.CompareTag("Ground") || other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
