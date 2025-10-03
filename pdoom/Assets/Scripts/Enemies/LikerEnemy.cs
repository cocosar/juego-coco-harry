using UnityEngine;

public class LikerEnemy : Enemy
{
    [Header("Patrol Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float patrolDistance = 5f;
    [SerializeField] private Transform edgeCheck;
    [SerializeField] private float edgeCheckDistance = 0.5f;
    [SerializeField] private LayerMask groundLayer;

    private Vector3 startPosition;
    private int direction = 1; // 1 = right, -1 = left
    private bool movingRight = true;

    protected override void Awake()
    {
        base.Awake();
        startPosition = transform.position;
    }

    private void Update()
    {
        Patrol();
        CheckEdge();
    }

    private void Patrol()
    {
        // Move enemy
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        // Flip sprite
        spriteRenderer.flipX = !movingRight;

        // Check if reached patrol distance
        float distanceFromStart = transform.position.x - startPosition.x;
        
        if (movingRight && distanceFromStart >= patrolDistance)
        {
            Flip();
        }
        else if (!movingRight && distanceFromStart <= -patrolDistance)
        {
            Flip();
        }
    }

    private void CheckEdge()
    {
        if (edgeCheck == null)
            return;

        // Check if there's ground ahead
        RaycastHit2D hit = Physics2D.Raycast(edgeCheck.position, Vector2.down, edgeCheckDistance, groundLayer);
        
        if (hit.collider == null)
        {
            // No ground ahead, turn around
            Flip();
        }
    }

    private void Flip()
    {
        movingRight = !movingRight;
        direction *= -1;
    }

    private void OnDrawGizmosSelected()
    {
        // Draw patrol range
        Gizmos.color = Color.yellow;
        Vector3 start = Application.isPlaying ? startPosition : transform.position;
        Gizmos.DrawLine(start + Vector3.left * patrolDistance, start + Vector3.right * patrolDistance);

        // Draw edge check
        if (edgeCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(edgeCheck.position, edgeCheck.position + Vector3.down * edgeCheckDistance);
        }
    }
}
