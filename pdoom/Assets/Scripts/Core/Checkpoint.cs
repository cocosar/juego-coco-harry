using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private bool isActivated = false;
    [SerializeField] private Color inactiveColor = Color.gray;
    [SerializeField] private Color activeColor = Color.green;

    private SpriteRenderer spriteRenderer;
    private static Checkpoint currentActiveCheckpoint;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateVisual();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            ActivateCheckpoint();
        }
    }

    private void ActivateCheckpoint()
    {
        // Deactivate previous checkpoint
        if (currentActiveCheckpoint != null && currentActiveCheckpoint != this)
        {
            currentActiveCheckpoint.Deactivate();
        }

        isActivated = true;
        currentActiveCheckpoint = this;
        UpdateVisual();

        // Play checkpoint sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("Checkpoint");
        }

        Debug.Log("Checkpoint activated at: " + transform.position);
    }

    private void Deactivate()
    {
        isActivated = false;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = isActivated ? activeColor : inactiveColor;
        }
    }

    public bool IsActivated()
    {
        return isActivated;
    }

    public static Checkpoint GetActiveCheckpoint()
    {
        return currentActiveCheckpoint;
    }
}
