using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static int score = 0;
    public static int lastMilestone = 0;

    public TMP_Text scoreText;
    private float timer = 0f;

    void Update()
    {
        // Skoru her 1 saniyede bir artýr
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            score += 1;
            timer = 0f;
        }

        // UI'yý güncelle
        scoreText.text = "Score: " + score.ToString();
    }

    public static bool ShouldSpawnSplit()
    {
        if (score >= lastMilestone + 250)
        {
            lastMilestone += 250;
            return true;
        }
        return false;
    }

    public static void ResetScore()
    {
        score = 0;
        lastMilestone = 0;
    }
}
