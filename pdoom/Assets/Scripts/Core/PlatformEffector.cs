using UnityEngine;

public class PlatformEffector : MonoBehaviour
{
    [Header("One-Way Platform Settings")]
    [SerializeField] private bool isOneWay = true;
    
    private PlatformEffector2D platformEffector;

    private void Awake()
    {
        platformEffector = GetComponent<PlatformEffector2D>();
        
        if (platformEffector == null && isOneWay)
        {
            platformEffector = gameObject.AddComponent<PlatformEffector2D>();
            platformEffector.useOneWay = true;
            platformEffector.surfaceArc = 180f;
        }
    }

    private void Update()
    {
        // Allow player to drop through platform by pressing down
        if (isOneWay && Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            // Temporarily disable collision
            // This would need additional logic with player detection
        }
    }
}
