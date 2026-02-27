using UnityEngine;

public class BreakablePlatform : MonoBehaviour
{
    public float breakDelay = 0.1f;

    private bool breaking;

    public void TriggerBreak()
    {
        if (breaking) return;
        breaking = true;

        Invoke(nameof(BreakNow), breakDelay);
    }

    private void BreakNow()
    {
        Destroy(gameObject);
    }
}