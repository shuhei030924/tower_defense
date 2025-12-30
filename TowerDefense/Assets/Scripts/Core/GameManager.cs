using UnityEngine;
using System;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    public int startingMoney = 150;
    public int startingLives = 20;
    public float gameSpeed = 1f;
    public int currentMapIndex = 0;

    public int Money { get; private set; }
    public int Lives { get; private set; }
    public int EnemiesKilled { get; private set; }
    public int TotalMoneyEarned { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsVictory { get; private set; }

    public event Action<int> OnMoneyChanged;
    public event Action<int> OnLivesChanged;
    public event Action OnGameOver;
    public event Action OnVictory;
    public event Action<float> OnGameSpeedChanged;

    // Ability cooldowns
    private Dictionary<AbilityType, float> abilityCooldowns = new Dictionary<AbilityType, float>();
    private Dictionary<AbilityType, float> abilityMaxCooldowns = new Dictionary<AbilityType, float>()
    {
        { AbilityType.Airstrike, 60f },
        { AbilityType.Freeze, 45f },
        { AbilityType.GoldRush, 90f },
        { AbilityType.Repair, 120f }
    };
    
    private bool isGoldRushActive = false;
    private float goldRushTimer = 0f;
    private float goldRushDuration = 15f;
    
    public event Action<AbilityType, float> OnAbilityCooldownChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Initialize ability cooldowns
        foreach (var ability in abilityMaxCooldowns.Keys)
        {
            abilityCooldowns[ability] = 0f;
        }
    }

    private void Start()
    {
        // Load save data
        SaveSystem.Load();
        
        Money = startingMoney;
        Lives = startingLives;
        EnemiesKilled = 0;
        TotalMoneyEarned = 0;
        IsGameOver = false;
        IsVictory = false;
        gameSpeed = 1f;
        Time.timeScale = gameSpeed;
        
        UpdateUI();
    }
    
    private void Update()
    {
        // Update ability cooldowns
        foreach (var ability in new List<AbilityType>(abilityCooldowns.Keys))
        {
            if (abilityCooldowns[ability] > 0)
            {
                abilityCooldowns[ability] -= Time.deltaTime;
                if (abilityCooldowns[ability] < 0)
                    abilityCooldowns[ability] = 0;
                OnAbilityCooldownChanged?.Invoke(ability, abilityCooldowns[ability]);
            }
        }
        
        // Gold Rush timer
        if (isGoldRushActive)
        {
            goldRushTimer -= Time.deltaTime;
            if (goldRushTimer <= 0)
            {
                isGoldRushActive = false;
            }
        }
    }

    public void AddMoney(int amount)
    {
        if (isGoldRushActive)
            amount = Mathf.RoundToInt(amount * 2f);
        
        Money += amount;
        TotalMoneyEarned += amount;
        OnMoneyChanged?.Invoke(Money);
    }

    public bool SpendMoney(int amount)
    {
        if (Money >= amount)
        {
            Money -= amount;
            OnMoneyChanged?.Invoke(Money);
            return true;
        }
        return false;
    }
    
    public void AddKill()
    {
        EnemiesKilled++;
    }

    public void TakeDamage(int damage)
    {
        if (IsGameOver || IsVictory) return;
        
        Lives -= damage;
        OnLivesChanged?.Invoke(Lives);

        if (Lives <= 0)
        {
            Lives = 0;
            GameOver();
        }
    }
    
    public void HealLives(int amount)
    {
        Lives = Mathf.Min(Lives + amount, startingLives);
        OnLivesChanged?.Invoke(Lives);
    }

    private void GameOver()
    {
        IsGameOver = true;
        Debug.Log("Game Over!");
        
        // Record stats
        SaveSystem.RecordStats(LevelManager.Instance?.WaveIndex ?? 0, EnemiesKilled, TotalMoneyEarned);
        
        OnGameOver?.Invoke();
    }
    
    public void Victory()
    {
        if (IsGameOver) return;
        IsVictory = true;
        Debug.Log("Victory!");
        
        // Calculate stars (1-3 based on lives remaining)
        int stars = Lives >= startingLives * 0.8f ? 3 : (Lives >= startingLives * 0.4f ? 2 : 1);
        SaveSystem.AddStars(currentMapIndex, stars);
        SaveSystem.RecordStats(LevelManager.Instance?.WaveIndex ?? 0, EnemiesKilled, TotalMoneyEarned);
        
        OnVictory?.Invoke();
    }
    
    public void SetGameSpeed(float speed)
    {
        gameSpeed = Mathf.Clamp(speed, 0.5f, 3f);
        Time.timeScale = gameSpeed;
        OnGameSpeedChanged?.Invoke(gameSpeed);
    }
    
    public void ToggleGameSpeed()
    {
        if (gameSpeed < 1.5f)
            SetGameSpeed(2f);
        else if (gameSpeed < 2.5f)
            SetGameSpeed(3f);
        else
            SetGameSpeed(1f);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Instance = null;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    public void LoadMap(int mapIndex)
    {
        if (mapIndex >= 0 && mapIndex < MapDatabase.Maps.Length)
        {
            if (SaveSystem.CurrentSave.mapsUnlocked[mapIndex])
            {
                currentMapIndex = mapIndex;
                RestartGame();
            }
        }
    }

    private void UpdateUI()
    {
        OnMoneyChanged?.Invoke(Money);
        OnLivesChanged?.Invoke(Lives);
    }
    
    // === ABILITIES ===
    
    public bool CanUseAbility(AbilityType ability)
    {
        return abilityCooldowns.ContainsKey(ability) && abilityCooldowns[ability] <= 0;
    }
    
    public float GetAbilityCooldown(AbilityType ability)
    {
        return abilityCooldowns.ContainsKey(ability) ? abilityCooldowns[ability] : 0f;
    }
    
    public float GetAbilityMaxCooldown(AbilityType ability)
    {
        return abilityMaxCooldowns.ContainsKey(ability) ? abilityMaxCooldowns[ability] : 0f;
    }
    
    public void UseAbility(AbilityType ability, Vector3? targetPosition = null)
    {
        if (!CanUseAbility(ability)) return;
        
        switch (ability)
        {
            case AbilityType.Airstrike:
                if (targetPosition.HasValue)
                    PerformAirstrike(targetPosition.Value);
                break;
            case AbilityType.Freeze:
                PerformFreeze();
                break;
            case AbilityType.GoldRush:
                PerformGoldRush();
                break;
            case AbilityType.Repair:
                PerformRepair();
                break;
        }
        
        abilityCooldowns[ability] = abilityMaxCooldowns[ability];
        OnAbilityCooldownChanged?.Invoke(ability, abilityCooldowns[ability]);
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound("ability");
    }
    
    void PerformAirstrike(Vector3 position)
    {
        float radius = 3f;
        int damage = 100;
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, radius);
        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
        
        if (EffectsManager.Instance != null)
            EffectsManager.Instance.SpawnExplosion(position, radius);
    }
    
    void PerformFreeze()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        foreach (Enemy enemy in enemies)
        {
            enemy.ApplySlow(0f, 3f);  // Complete freeze for 3 seconds
        }
        
        if (EffectsManager.Instance != null)
            EffectsManager.Instance.SpawnFreezeEffect();
    }
    
    void PerformGoldRush()
    {
        isGoldRushActive = true;
        goldRushTimer = goldRushDuration;
    }
    
    void PerformRepair()
    {
        HealLives(5);
    }
    
    public bool IsGoldRushActive => isGoldRushActive;
}

public enum AbilityType
{
    Airstrike,
    Freeze,
    GoldRush,
    Repair
}
