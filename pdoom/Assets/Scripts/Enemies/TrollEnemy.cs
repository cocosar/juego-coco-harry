using UnityEngine;

public class TrollEnemy : Enemy
{
    [Header("Combat Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private float detectionRange = 10f;

    [Header("Patrol Settings (Optional)")]
    [SerializeField] private bool shouldPatrol = false;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float patrolDistance = 3f;

    private Transform player;
    private float nextFireTime;
    private Vector3 startPosition;
    private int direction = 1;

    protected override void Awake()
    {
        base.Awake();
        startPosition = transform.position;
    }

    private void Start()
    {
        // Find player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (shouldPatrol)
        {
            Patrol();
        }

        if (player != null && IsPlayerInRange())
        {
            FacePlayer();
            
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    private void Patrol()
    {
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        
        float distanceFromStart = transform.position.x - startPosition.x;
        
        if (distanceFromStart >= patrolDistance || distanceFromStart <= -patrolDistance)
        {
            direction *= -1;
        }
    }

    private bool IsPlayerInRange()
    {
        return Vector2.Distance(transform.position, player.position) <= detectionRange;
    }

    private void FacePlayer()
    {
        // Flip sprite to face player
        spriteRenderer.flipX = player.position.x < transform.position.x;
    }

    private void Shoot()
    {
        if (projectilePrefab == null || firePoint == null || player == null)
            return;

        // Calculate direction to player
        Vector2 directionToPlayer = (player.position - firePoint.position).normalized;

        // Instantiate projectile
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.Initialize(directionToPlayer, projectileSpeed, "Player");
        }

        // Play shoot sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("EnemyShoot");
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Draw detection range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Draw patrol range if patrolling
        if (shouldPatrol)
        {
            Gizmos.color = Color.yellow;
            Vector3 start = Application.isPlaying ? startPosition : transform.position;
            Gizmos.DrawLine(start + Vector3.left * patrolDistance, start + Vector3.right * patrolDistance);
        }
    }
}
