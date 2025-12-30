using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    private Button button;
    
    void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnRestartClicked);
        }
    }
    
    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        
        // Clear singleton instances
        if (GameManager.Instance != null)
        {
            Destroy(GameManager.Instance.gameObject);
        }
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
