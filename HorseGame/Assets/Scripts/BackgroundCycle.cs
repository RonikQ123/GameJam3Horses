using UnityEngine;

public class SimpleBackgroundCycle : MonoBehaviour
{
    [Header("References")]
    public HeightScore heightScore; 

    [Header("Backgrounds (same order as thresholds)")]
    public GameObject[] backgrounds;

    [Header("Scores where each background starts")]
    public int[] startScores;

    private int currentIndex = -1;

    void Start()
    {
        SetBackground(0);
    }

    void Update()
    {
        if (heightScore == null || backgrounds == null || startScores == null) return;
        if (backgrounds.Length == 0 || backgrounds.Length != startScores.Length) return;

        int score = heightScore.CurrentScore;

        int bestIndex = 0;
        for (int i = 0; i < startScores.Length; i++)
        {
            if (score >= startScores[i])
                bestIndex = i;
        }

        if (bestIndex != currentIndex)
            SetBackground(bestIndex);
    }

    private void SetBackground(int index)
    {
        currentIndex = index;

        for (int i = 0; i < backgrounds.Length; i++)
        {
            if (backgrounds[i] != null)
                backgrounds[i].SetActive(i == index);
        }
    }
}