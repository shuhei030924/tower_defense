using UnityEngine;
using UnityEngine.UI;

public class TowerButton : MonoBehaviour
{
    public TowerType towerType;
    
    private Button button;
    private Image image;
    
    void Start()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
        
        // Register with UIManager
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RegisterTowerButton(towerType, button);
        }
        
        // Set color based on tower type
        if (image != null && GameDatabase.Towers.TryGetValue(towerType, out TowerInfo info))
        {
            image.color = info.color;
        }
    }
    
    void OnClick()
    {
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.SelectTowerToBuild(towerType);
        }
    }
}
