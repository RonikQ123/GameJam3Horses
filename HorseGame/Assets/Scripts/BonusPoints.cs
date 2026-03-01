using UnityEngine;

public class BonusPoints : MonoBehaviour
{
    public int bonusAmount = 50;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            player.PlayBonusSound();
        }

        HeightScore score = FindFirstObjectByType<HeightScore>();
        if (score != null)
        {
            score.AddBonus(bonusAmount);
        }

        Destroy(gameObject);
    }
}