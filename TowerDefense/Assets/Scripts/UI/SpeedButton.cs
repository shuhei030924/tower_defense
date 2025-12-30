using UnityEngine;
using UnityEngine.UI;

public class SpeedButton : MonoBehaviour
{
    public Text speedText;
    
    private Button button;
    
    void Start()
    {
        button = GetComponent<Button>();
        
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
        
        UpdateText(1f);
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameSpeedChanged += UpdateText;
        }
    }
    
    void OnClick()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ToggleGameSpeed();
        }
    }
    
    void UpdateText(float speed)
    {
        if (speedText != null)
        {
            speedText.text = speed.ToString("0") + "x";
        }
    }
    
    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameSpeedChanged -= UpdateText;
        }
    }
}
