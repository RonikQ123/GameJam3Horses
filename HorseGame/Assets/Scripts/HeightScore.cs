using UnityEngine;
using TMPro;

public class HeightScore : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestText;

    [Header("Scoring")]
    public float unitsToPoints = 10f;
    public int CurrentScore { get; private set; }   

    private float startY;
    private float maxY;
    private int bestScore;

    void Start()
    {
        startY = player.position.y;
        maxY = startY;

        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        UpdateUI(0);
        UpdateBestUI(bestScore);
    }

    void Update()
    {
        if (player.position.y > maxY)
        {
            maxY = player.position.y;

            int score = Mathf.Max(0, Mathf.FloorToInt((maxY - startY) * unitsToPoints));
            CurrentScore = score; 
            UpdateUI(score);

            if (score > bestScore)
            {
                bestScore = score;
                PlayerPrefs.SetInt("BestScore", bestScore);
                UpdateBestUI(bestScore);
            }
        }
    }

    public void AddBonus(int amount)
    {
        int currentScore = Mathf.Max(0, Mathf.FloorToInt((maxY - startY) * unitsToPoints));
        int newScore = currentScore + amount;

        UpdateUI(newScore);

        if (newScore > bestScore)
        {
            bestScore = newScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
            UpdateBestUI(bestScore);
        }
    }


    private void UpdateUI(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Height: {score}";
    }

    private void UpdateBestUI(int best)
    {
        if (bestText != null)
            bestText.text = $"Best: {best}";
    }
}