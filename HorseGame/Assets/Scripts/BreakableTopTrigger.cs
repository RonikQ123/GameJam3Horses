using UnityEngine;

public class BreakableTopTrigger : MonoBehaviour
{
    private BreakablePlatform parentPlatform;

    void Awake()
    {
        parentPlatform = GetComponentInParent<BreakablePlatform>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        parentPlatform.TriggerBreak();
    }
}