using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text finalScoreText;

    void OnEnable()
    {
        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: " + ScoreManager.score;
        }
        else
        {
            Debug.LogWarning("Final Score Text referansý atanmadý!");
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        // Ana menü sahnesinin adýnýn doðru olduðundan emin olun
        if (Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            Debug.LogError("MainMenu sahnesi build settings'de ekli deðil veya yanlýþ isim!");
        }
    }
}
