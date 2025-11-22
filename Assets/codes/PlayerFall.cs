using UnityEngine;

public class PlayerFall : MonoBehaviour
{
    public GameObject gameOverUI;

    private void Update()
    {
        if (transform.position.y < -5f) // Düþme yüksekliði, ayarlanabilir
        {
            GameOver();
        }
    }

    void GameOver()
    {
        Time.timeScale = 0f; // Oyunu durdur
        ScoreManager.ResetScore(); // Skoru sýfýrla
        gameOverUI.SetActive(true); // UI'yý göster
    }
}
