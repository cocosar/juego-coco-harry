using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Double Jump")]
    [SerializeField] private int maxJumps = 2;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    
    private float horizontalInput;
    private bool isGrounded;
    private int jumpsRemaining;
    
    // Dash
    private bool isDashing;
    private float dashTimeLeft;
    private float dashCooldownTimer;
    private int dashDirection;

    // Animation parameters
    private static readonly int IsRunning = Animator.StringToHash("isRunning");
    private static readonly int IsJumping = Animator.StringToHash("isJumping");
    private static readonly int IsDashing = Animator.StringToHash("isDashing");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (isDashing)
        {
            HandleDash();
            return;
        }

        HandleInput();
        CheckGroundStatus();
        UpdateAnimations();
        
        // Update dash cooldown
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (!isDashing)
        {
            HandleMovement();
        }
    }

    private void HandleInput()
    {
        // Horizontal movement
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Jump
        if (Input.GetButtonDown("Jump") && jumpsRemaining > 0)
        {
            Jump();
        }

        // Dash
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownTimer <= 0 && !isDashing)
        {
            StartDash();
        }
    }

    private void HandleMovement()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        // Flip sprite based on direction
        if (horizontalInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void CheckGroundStatus()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Reset jumps when landing
        if (isGrounded && !wasGrounded)
        {
            jumpsRemaining = maxJumps;
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        jumpsRemaining--;
        
        // Play jump sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("Jump");
        }
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimeLeft = dashDuration;
        dashCooldownTimer = dashCooldown;
        
        // Determine dash direction
        if (horizontalInput != 0)
        {
            dashDirection = horizontalInput > 0 ? 1 : -1;
        }
        else
        {
            dashDirection = spriteRenderer.flipX ? -1 : 1;
        }

        // Make player invulnerable during dash
        PlayerHealth playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.SetInvulnerable(true);
        }

        // Play dash sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("Dash");
        }
    }

    private void HandleDash()
    {
        dashTimeLeft -= Time.deltaTime;

        if (dashTimeLeft <= 0)
        {
            EndDash();
        }
        else
        {
            rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0);
        }
    }

    private void EndDash()
    {
        isDashing = false;
        
        // Remove invulnerability
        PlayerHealth playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.SetInvulnerable(false);
        }
    }

    private void UpdateAnimations()
    {
        if (animator != null)
        {
            animator.SetBool(IsRunning, Mathf.Abs(horizontalInput) > 0 && isGrounded);
            animator.SetBool(IsJumping, !isGrounded);
            animator.SetBool(IsDashing, isDashing);
        }
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public float GetDashCooldownPercent()
    {
        return Mathf.Clamp01(1 - (dashCooldownTimer / dashCooldown));
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
