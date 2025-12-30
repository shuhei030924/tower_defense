using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD Elements")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI wavePreviewText;
    public TextMeshProUGUI speedText;

    [Header("Game Over Panel")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI statsText;
    public GameObject starsContainer;

    [Header("Tower Selection Panel")]
    public GameObject towerSelectionPanel;
    public Transform towerButtonContainer;

    [Header("Tower Info Panel")]
    public GameObject towerInfoPanel;
    public TextMeshProUGUI towerNameText;
    public TextMeshProUGUI towerStatsText;
    public Button upgradeButton;
    public TextMeshProUGUI upgradeButtonText;
    public Button sellButton;
    public TextMeshProUGUI sellButtonText;

    [Header("Ability Buttons")]
    public Button[] abilityButtons;
    public Image[] abilityCooldownImages;

    [Header("Speed Button")]
    public Button speedButton;

    private Dictionary<TowerType, Button> towerButtons = new Dictionary<TowerType, Button>();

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

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        if (towerInfoPanel != null)
            towerInfoPanel.SetActive(false);

        // Subscribe to events
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged += UpdateMoneyUI;
            GameManager.Instance.OnLivesChanged += UpdateLivesUI;
            GameManager.Instance.OnGameOver += ShowGameOver;
            GameManager.Instance.OnVictory += ShowVictory;
            GameManager.Instance.OnGameSpeedChanged += UpdateSpeedUI;
            GameManager.Instance.OnAbilityCooldownChanged += UpdateAbilityCooldown;
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnWaveChanged += UpdateWaveUI;
            LevelManager.Instance.OnWavePreview += UpdateWavePreview;
        }
        
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.OnTowerSelected += ShowTowerInfo;
            BuildManager.Instance.OnTowerDeselected += HideTowerInfo;
        }
        
        // Connect button click events
        if (upgradeButton != null)
            upgradeButton.onClick.AddListener(OnUpgradeButtonClicked);
        
        if (sellButton != null)
            sellButton.onClick.AddListener(OnSellButtonClicked);
        
        if (speedButton != null)
            speedButton.onClick.AddListener(OnSpeedButtonClicked);
        
        UpdateSpeedUI(1f);
    }

    public void UpdateMoneyUI(int money)
    {
        if (moneyText != null)
            moneyText.text = "$" + money.ToString();
        
        // Update tower button affordability
        UpdateTowerButtonStates();
    }

    public void UpdateLivesUI(int lives)
    {
        if (livesText != null)
            livesText.text = "♥ " + lives.ToString();
    }

    public void UpdateWaveUI(int wave)
    {
        if (waveText != null)
        {
            int totalWaves = LevelManager.Instance != null ? LevelManager.Instance.totalWaves : 15;
            waveText.text = "Wave " + wave.ToString() + " / " + totalWaves;
        }
    }
    
    public void UpdateWavePreview(WaveDefinition wave)
    {
        if (wavePreviewText != null && LevelManager.Instance != null)
        {
            wavePreviewText.text = LevelManager.Instance.GetWavePreviewText();
        }
    }
    
    public void UpdateSpeedUI(float speed)
    {
        if (speedText != null)
        {
            speedText.text = speed.ToString("0.0") + "x";
        }
    }
    
    void UpdateTowerButtonStates()
    {
        foreach (var kvp in towerButtons)
        {
            if (BuildManager.Instance != null)
            {
                bool canAfford = BuildManager.Instance.CanAfford(kvp.Key);
                kvp.Value.interactable = canAfford;
                
                // Visual feedback
                Image img = kvp.Value.GetComponent<Image>();
                if (img != null)
                {
                    Color c = img.color;
                    c.a = canAfford ? 1f : 0.5f;
                    img.color = c;
                }
            }
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverText != null)
                gameOverText.text = "GAME OVER";
            
            ShowStats(0);
        }
    }

    public void ShowVictory()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverText != null)
            {
                gameOverText.text = "VICTORY!";
                gameOverText.color = Color.green;
            }
            
            // Calculate stars
            int lives = GameManager.Instance?.Lives ?? 0;
            int maxLives = GameManager.Instance?.startingLives ?? 20;
            int stars = lives >= maxLives * 0.8f ? 3 : (lives >= maxLives * 0.4f ? 2 : 1);
            
            ShowStats(stars);
        }
    }
    
    void ShowStats(int stars)
    {
        if (statsText != null)
        {
            string stats = "";
            if (GameManager.Instance != null)
            {
                stats += "Enemies Killed: " + GameManager.Instance.EnemiesKilled + "\n";
                stats += "Money Earned: $" + GameManager.Instance.TotalMoneyEarned + "\n";
                stats += "Wave Reached: " + (LevelManager.Instance?.WaveIndex ?? 0);
            }
            statsText.text = stats;
        }
        
        // Show stars
        if (starsContainer != null)
        {
            for (int i = 0; i < starsContainer.transform.childCount; i++)
            {
                Image starImg = starsContainer.transform.GetChild(i).GetComponent<Image>();
                if (starImg != null)
                {
                    starImg.color = i < stars ? Color.yellow : Color.gray;
                }
            }
        }
    }
    
    public void ShowTowerInfo(Tower tower)
    {
        if (towerInfoPanel == null) return;
        
        towerInfoPanel.SetActive(true);
        
        TowerInfo info = BuildManager.Instance?.GetTowerInfo(tower.towerType);
        
        if (towerNameText != null)
        {
            towerNameText.text = (info?.displayName ?? tower.towerType.ToString()) + " Lv." + tower.level;
        }
        
        if (towerStatsText != null)
        {
            string stats = "Damage: " + tower.damage + "\n";
            stats += "Range: " + tower.range.ToString("0.0") + "\n";
            stats += "Fire Rate: " + tower.fireRate.ToString("0.0") + "/s";
            if (tower.isSlowTower)
                stats += "\nSlow: " + (tower.slowAmount * 100) + "%";
            if (tower.isAreaDamage)
                stats += "\nArea: " + tower.areaRadius.ToString("0.0");
            towerStatsText.text = stats;
        }
        
        if (upgradeButton != null)
        {
            bool canUpgrade = tower.CanUpgrade();
            upgradeButton.interactable = canUpgrade;
            
            if (upgradeButtonText != null)
            {
                if (tower.level >= (info?.maxLevel ?? 3))
                    upgradeButtonText.text = "MAX";
                else
                    upgradeButtonText.text = "Upgrade\n$" + tower.GetUpgradeCost();
            }
        }
        
        if (sellButton != null && sellButtonText != null)
        {
            sellButtonText.text = "Sell\n$" + tower.GetSellValue();
        }
    }
    
    public void HideTowerInfo()
    {
        if (towerInfoPanel != null)
            towerInfoPanel.SetActive(false);
    }
    
    public void OnUpgradeButtonClicked()
    {
        BuildManager.Instance?.UpgradeSelectedTower();
    }
    
    public void OnSellButtonClicked()
    {
        BuildManager.Instance?.SellSelectedTower();
    }
    
    public void OnSpeedButtonClicked()
    {
        GameManager.Instance?.ToggleGameSpeed();
    }
    
    public void OnTowerButtonClicked(int towerTypeIndex)
    {
        TowerType type = (TowerType)towerTypeIndex;
        BuildManager.Instance?.SelectTowerToBuild(type);
    }
    
    public void OnAbilityButtonClicked(int abilityIndex)
    {
        AbilityType ability = (AbilityType)abilityIndex;
        
        if (ability == AbilityType.Airstrike)
        {
            // Need to select position - for now use mouse position
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(UnityEngine.InputSystem.Mouse.current.position.ReadValue());
            mousePos.z = 0;
            GameManager.Instance?.UseAbility(ability, mousePos);
        }
        else
        {
            GameManager.Instance?.UseAbility(ability);
        }
    }
    
    void UpdateAbilityCooldown(AbilityType ability, float remaining)
    {
        int index = (int)ability;
        if (abilityButtons != null && index < abilityButtons.Length)
        {
            abilityButtons[index].interactable = remaining <= 0;
        }
        
        if (abilityCooldownImages != null && index < abilityCooldownImages.Length)
        {
            float max = GameManager.Instance?.GetAbilityMaxCooldown(ability) ?? 60f;
            abilityCooldownImages[index].fillAmount = remaining / max;
        }
    }

    public void RestartGame()
    {
        GameManager.Instance?.RestartGame();
    }
    
    public void RegisterTowerButton(TowerType type, Button button)
    {
        towerButtons[type] = button;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged -= UpdateMoneyUI;
            GameManager.Instance.OnLivesChanged -= UpdateLivesUI;
            GameManager.Instance.OnGameOver -= ShowGameOver;
            GameManager.Instance.OnVictory -= ShowVictory;
            GameManager.Instance.OnGameSpeedChanged -= UpdateSpeedUI;
            GameManager.Instance.OnAbilityCooldownChanged -= UpdateAbilityCooldown;
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnWaveChanged -= UpdateWaveUI;
            LevelManager.Instance.OnWavePreview -= UpdateWavePreview;
        }
        
        if (BuildManager.Instance != null)
        {
            BuildManager.Instance.OnTowerSelected -= ShowTowerInfo;
            BuildManager.Instance.OnTowerDeselected -= HideTowerInfo;
        }
    }
}
