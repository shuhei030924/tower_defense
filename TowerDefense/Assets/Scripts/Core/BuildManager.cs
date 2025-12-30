using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    [Header("Prefabs")]
    public GameObject towerPrefab;
    public GameObject bulletPrefab;

    [Header("Build Settings")]
    public TowerType selectedTowerType = TowerType.Basic;
    public bool isBuilding = false;
    
    private Node selectedNode;
    private Tower selectedTower;

    public event System.Action<Tower> OnTowerSelected;
    public event System.Action OnTowerDeselected;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SelectTowerToBuild(TowerType type)
    {
        if (!SaveSystem.CurrentSave.towersUnlocked[(int)type])
        {
            Debug.Log("Tower not unlocked!");
            return;
        }
        
        selectedTowerType = type;
        isBuilding = true;
        DeselectTower();
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound("select");
    }
    
    public void CancelBuild()
    {
        isBuilding = false;
    }

    public int GetTowerCost(TowerType type)
    {
        if (GameDatabase.Towers.TryGetValue(type, out TowerInfo info))
        {
            return info.cost;
        }
        return 100;
    }
    
    public TowerInfo GetTowerInfo(TowerType type)
    {
        GameDatabase.Towers.TryGetValue(type, out TowerInfo info);
        return info;
    }

    public bool CanAfford(TowerType type)
    {
        return GameManager.Instance != null && GameManager.Instance.Money >= GetTowerCost(type);
    }

    public GameObject BuildTowerOn(Node node)
    {
        if (!isBuilding) return null;
        
        int cost = GetTowerCost(selectedTowerType);
        
        if (GameManager.Instance != null && GameManager.Instance.SpendMoney(cost))
        {
            GameObject towerGO = Instantiate(towerPrefab, node.transform.position, Quaternion.identity);
            towerGO.transform.SetParent(node.transform);
            
            Tower tower = towerGO.GetComponent<Tower>();
            if (tower != null)
            {
                tower.Initialize(selectedTowerType);
                tower.bulletPrefab = bulletPrefab;
            }
            
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySound("build");
            
            isBuilding = false;
            return towerGO;
        }
        
        return null;
    }
    
    public void SelectTower(Tower tower)
    {
        if (tower == selectedTower) return;
        
        DeselectTower();
        selectedTower = tower;
        isBuilding = false;
        
        OnTowerSelected?.Invoke(tower);
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound("select");
    }
    
    public void DeselectTower()
    {
        if (selectedTower != null)
        {
            selectedTower = null;
            OnTowerDeselected?.Invoke();
        }
    }
    
    public Tower GetSelectedTower()
    {
        return selectedTower;
    }
    
    public void UpgradeSelectedTower()
    {
        if (selectedTower != null && selectedTower.CanUpgrade())
        {
            selectedTower.Upgrade();
            OnTowerSelected?.Invoke(selectedTower);  // Refresh UI
        }
    }
    
    public void SellSelectedTower()
    {
        if (selectedTower != null)
        {
            selectedTower.Sell();
            DeselectTower();
        }
    }
}
