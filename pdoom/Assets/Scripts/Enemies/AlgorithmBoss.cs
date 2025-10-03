using UnityEngine;
using System.Collections;

public class AlgorithmBoss : Enemy
{
    [Header("Boss Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform[] firePoints;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float fireRate = 1.5f;

    [Header("Movement Pattern")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float patternRadius = 5f;
    [SerializeField] private float patternSpeed = 1f;

    [Header("Phases")]
    [SerializeField] private int phase2HealthThreshold = 10;
    [SerializeField] private int phase3HealthThreshold = 5;

    private Transform player;
    private float nextFireTime;
    private Vector3 centerPosition;
    private float angle = 0f;
    private int currentPhase = 1;

    protected override void Awake()
    {
        base.Awake();
        maxHealth = 20;
        currentHealth = maxHealth;
        scoreValue = 100;
        centerPosition = transform.position;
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
        UpdatePhase();
        MovementPattern();
        AttackPattern();
    }

    private void UpdatePhase()
    {
        if (currentHealth <= phase3HealthThreshold && currentPhase < 3)
        {
            currentPhase = 3;
            fireRate = 0.8f; // Faster attacks
        }
        else if (currentHealth <= phase2HealthThreshold && currentPhase < 2)
        {
            currentPhase = 2;
            fireRate = 1.0f;
        }
    }

    private void MovementPattern()
    {
        // Figure-8 or circular pattern
        angle += patternSpeed * Time.deltaTime;
        
        float x = Mathf.Sin(angle) * patternRadius;
        float y = Mathf.Sin(angle * 2) * (patternRadius * 0.5f); // Figure-8 pattern
        
        Vector3 targetPosition = centerPosition + new Vector3(x, y, 0);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }

    private void AttackPattern()
    {
        if (Time.time >= nextFireTime)
        {
            switch (currentPhase)
            {
                case 1:
                    ShootSingle();
                    break;
                case 2:
                    ShootSpread();
                    break;
                case 3:
                    ShootCircular();
                    break;
            }
            
            nextFireTime = Time.time + fireRate;
        }
    }

    private void ShootSingle()
    {
        if (player == null || firePoints.Length == 0)
            return;

        Transform firePoint = firePoints[0];
        Vector2 direction = (player.position - firePoint.position).normalized;
        SpawnProjectile(firePoint.position, direction);
    }

    private void ShootSpread()
    {
        if (player == null || firePoints.Length == 0)
            return;

        foreach (Transform firePoint in firePoints)
        {
            Vector2 direction = (player.position - firePoint.position).normalized;
            SpawnProjectile(firePoint.position, direction);
        }
    }

    private void ShootCircular()
    {
        if (firePoints.Length == 0)
            return;

        int projectileCount = 8;
        float angleStep = 360f / projectileCount;
        
        for (int i = 0; i < projectileCount; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            SpawnProjectile(firePoints[0].position, direction);
        }
    }

    private void SpawnProjectile(Vector3 position, Vector2 direction)
    {
        if (projectilePrefab == null)
            return;

        GameObject projectile = Instantiate(projectilePrefab, position, Quaternion.identity);
        
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.Initialize(direction, projectileSpeed, "Player");
        }
    }

    protected override void Die()
    {
        // Boss defeated - trigger victory
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
            GameManager.Instance.BossDefeated();
        }

        // Play boss death sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("BossDeath");
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        // Draw movement pattern range
        Gizmos.color = Color.cyan;
        Vector3 center = Application.isPlaying ? centerPosition : transform.position;
        Gizmos.DrawWireSphere(center, patternRadius);
    }
}
