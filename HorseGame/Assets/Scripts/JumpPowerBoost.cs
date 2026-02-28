using UnityEngine;

public class JumpPowerBoost : MonoBehaviour
{
    public float boostVelocity = 16f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement pm = other.GetComponent<PlayerMovement>();
        if (pm != null)
        {
            pm.Boost(boostVelocity);
        }

        Destroy(gameObject);
    }
}