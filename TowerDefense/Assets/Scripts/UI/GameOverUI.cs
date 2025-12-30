using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI statsText;
    public Button restartButton;
    public Button quitButton;

    private void Start()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    public void ShowGameOver(int wavesCompleted, int enemiesKilled)
    {
        gameObject.SetActive(true);
        
        if (titleText != null)
            titleText.text = "GAME OVER";
        
        if (statsText != null)
            statsText.text = $"Waves Completed: {wavesCompleted}";
    }

    public void ShowVictory(int wavesCompleted)
    {
        gameObject.SetActive(true);
        
        if (titleText != null)
            titleText.text = "VICTORY!";
        
        if (statsText != null)
            statsText.text = $"All {wavesCompleted} Waves Cleared!";
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
