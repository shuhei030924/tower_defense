using UnityEngine;
using System.Collections.Generic;

public class GameDatabase : MonoBehaviour
{
    public static GameDatabase Instance { get; private set; }
    
    // Tower definitions
    public static Dictionary<TowerType, TowerInfo> Towers = new Dictionary<TowerType, TowerInfo>
    {
        { TowerType.Basic, new TowerInfo {
            type = TowerType.Basic,
            displayName = "Basic",
            cost = 100,
            range = 5f,
            fireRate = 1.5f,
            damage = 15,
            color = Color.blue,
            maxLevel = 3,
            upgradeCosts = new int[] { 0, 75, 150 },
            damageMultipliers = new float[] { 1f, 1.5f, 2f },
            rangeMultipliers = new float[] { 1f, 1.1f, 1.2f },
            fireRateMultipliers = new float[] { 1f, 1.2f, 1.4f }
        }},
        { TowerType.Sniper, new TowerInfo {
            type = TowerType.Sniper,
            displayName = "Sniper",
            cost = 150,
            range = 10f,
            fireRate = 0.5f,
            damage = 50,
            color = new Color(0.2f, 0.6f, 0.2f), // Dark green
            maxLevel = 3,
            upgradeCosts = new int[] { 0, 100, 200 },
            damageMultipliers = new float[] { 1f, 1.5f, 2.5f },
            rangeMultipliers = new float[] { 1f, 1.15f, 1.3f },
            fireRateMultipliers = new float[] { 1f, 1.1f, 1.2f }
        }},
        { TowerType.MachineGun, new TowerInfo {
            type = TowerType.MachineGun,
            displayName = "MachineGun",
            cost = 120,
            range = 4f,
            fireRate = 5f,
            damage = 5,
            color = new Color(1f, 0.5f, 0f), // Orange
            maxLevel = 3,
            upgradeCosts = new int[] { 0, 80, 160 },
            damageMultipliers = new float[] { 1f, 1.3f, 1.6f },
            rangeMultipliers = new float[] { 1f, 1.1f, 1.2f },
            fireRateMultipliers = new float[] { 1f, 1.3f, 1.6f }
        }},
        { TowerType.Slow, new TowerInfo {
            type = TowerType.Slow,
            displayName = "Slow",
            cost = 80,
            range = 4f,
            fireRate = 2f,
            damage = 0,
            isSlowTower = true,
            slowAmount = 0.5f,
            color = Color.cyan,
            maxLevel = 3,
            upgradeCosts = new int[] { 0, 60, 120 },
            damageMultipliers = new float[] { 1f, 1f, 1f },
            rangeMultipliers = new float[] { 1f, 1.2f, 1.5f },
            fireRateMultipliers = new float[] { 1f, 1.2f, 1.4f }
        }},
        { TowerType.Cannon, new TowerInfo {
            type = TowerType.Cannon,
            displayName = "Cannon",
            cost = 200,
            range = 5f,
            fireRate = 0.8f,
            damage = 30,
            isAreaDamage = true,
            areaRadius = 2f,
            color = new Color(0.8f, 0.2f, 0.2f), // Dark red
            maxLevel = 3,
            upgradeCosts = new int[] { 0, 150, 300 },
            damageMultipliers = new float[] { 1f, 1.4f, 2f },
            rangeMultipliers = new float[] { 1f, 1.1f, 1.2f },
            fireRateMultipliers = new float[] { 1f, 1.15f, 1.3f }
        }},
        { TowerType.Tesla, new TowerInfo {
            type = TowerType.Tesla,
            displayName = "Tesla",
            cost = 250,
            range = 6f,
            fireRate = 1.2f,
            damage = 20,
            color = new Color(0.6f, 0.2f, 0.8f), // Purple
            maxLevel = 3,
            upgradeCosts = new int[] { 0, 175, 350 },
            damageMultipliers = new float[] { 1f, 1.4f, 2f },
            rangeMultipliers = new float[] { 1f, 1.15f, 1.3f },
            fireRateMultipliers = new float[] { 1f, 1.2f, 1.4f }
        }}
    };
    
    // Enemy definitions
    public static Dictionary<EnemyType, EnemyInfo> Enemies = new Dictionary<EnemyType, EnemyInfo>
    {
        { EnemyType.Normal, new EnemyInfo {
            type = EnemyType.Normal,
            displayName = "Normal",
            maxHealth = 20,
            speed = 1.5f,
            moneyReward = 25,
            damageToBase = 1,
            color = Color.red
        }},
        { EnemyType.Speed, new EnemyInfo {
            type = EnemyType.Speed,
            displayName = "Speed",
            maxHealth = 12,
            speed = 3.5f,
            moneyReward = 30,
            damageToBase = 1,
            color = Color.yellow
        }},
        { EnemyType.Tank, new EnemyInfo {
            type = EnemyType.Tank,
            displayName = "Tank",
            maxHealth = 80,
            speed = 0.8f,
            moneyReward = 60,
            damageToBase = 2,
            color = new Color(0.4f, 0.4f, 0.4f) // Gray
        }},
        { EnemyType.Healer, new EnemyInfo {
            type = EnemyType.Healer,
            displayName = "Healer",
            maxHealth = 25,
            speed = 1.2f,
            moneyReward = 45,
            damageToBase = 1,
            color = new Color(0.4f, 1f, 0.4f) // Light green
        }},
        { EnemyType.Boss, new EnemyInfo {
            type = EnemyType.Boss,
            displayName = "BOSS",
            maxHealth = 300,
            speed = 0.6f,
            moneyReward = 250,
            damageToBase = 10,
            color = new Color(0.5f, 0f, 0.5f), // Dark purple
            isBoss = true
        }},
        { EnemyType.Splitter, new EnemyInfo {
            type = EnemyType.Splitter,
            displayName = "Splitter",
            maxHealth = 40,
            speed = 1.2f,
            moneyReward = 40,
            damageToBase = 1,
            color = new Color(1f, 0.5f, 1f), // Pink
            canSplit = true,
            splitCount = 2
        }},
        { EnemyType.Stealth, new EnemyInfo {
            type = EnemyType.Stealth,
            displayName = "Stealth",
            maxHealth = 15,
            speed = 2f,
            moneyReward = 50,
            damageToBase = 2,
            color = new Color(0.3f, 0.3f, 0.5f, 0.5f) // Translucent blue
        }}
    };
    
    // Wave definitions
    public static WaveDefinition[] GetWaveDefinitions()
    {
        return new WaveDefinition[]
        {
            // Wave 1-3: Tutorial (Normal only)
            new WaveDefinition { waveNumber = 1, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Normal, count = 3, interval = 1.5f }
            }},
            new WaveDefinition { waveNumber = 2, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Normal, count = 5, interval = 1.2f }
            }},
            new WaveDefinition { waveNumber = 3, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Normal, count = 7, interval = 1f }
            }},
            // Wave 4-6: Speed enemies
            new WaveDefinition { waveNumber = 4, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Normal, count = 5, interval = 1f },
                new EnemySpawn { type = EnemyType.Speed, count = 3, interval = 0.8f }
            }},
            new WaveDefinition { waveNumber = 5, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Speed, count = 6, interval = 0.7f },
                new EnemySpawn { type = EnemyType.Normal, count = 4, interval = 1f }
            }},
            new WaveDefinition { waveNumber = 6, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Normal, count = 8, interval = 0.9f },
                new EnemySpawn { type = EnemyType.Speed, count = 5, interval = 0.6f }
            }},
            // Wave 7-9: Tank enemies
            new WaveDefinition { waveNumber = 7, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Tank, count = 2, interval = 2f },
                new EnemySpawn { type = EnemyType.Normal, count = 6, interval = 1f }
            }},
            new WaveDefinition { waveNumber = 8, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Tank, count = 3, interval = 1.8f },
                new EnemySpawn { type = EnemyType.Speed, count = 5, interval = 0.7f }
            }},
            new WaveDefinition { waveNumber = 9, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Tank, count = 4, interval = 1.5f },
                new EnemySpawn { type = EnemyType.Normal, count = 8, interval = 0.8f },
                new EnemySpawn { type = EnemyType.Speed, count = 4, interval = 0.6f }
            }},
            // Wave 10: Mini-Boss
            new WaveDefinition { waveNumber = 10, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Healer, count = 2, interval = 2f },
                new EnemySpawn { type = EnemyType.Tank, count = 3, interval = 1.5f },
                new EnemySpawn { type = EnemyType.Splitter, count = 2, interval = 2f }
            }},
            // Wave 11-14: Mixed waves
            new WaveDefinition { waveNumber = 11, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Normal, count = 10, interval = 0.7f },
                new EnemySpawn { type = EnemyType.Speed, count = 6, interval = 0.5f },
                new EnemySpawn { type = EnemyType.Tank, count = 3, interval = 1.5f }
            }},
            new WaveDefinition { waveNumber = 12, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Splitter, count = 4, interval = 1.5f },
                new EnemySpawn { type = EnemyType.Healer, count = 3, interval = 2f },
                new EnemySpawn { type = EnemyType.Speed, count = 8, interval = 0.5f }
            }},
            new WaveDefinition { waveNumber = 13, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Stealth, count = 5, interval = 1f },
                new EnemySpawn { type = EnemyType.Tank, count = 5, interval = 1.2f },
                new EnemySpawn { type = EnemyType.Normal, count = 10, interval = 0.6f }
            }},
            new WaveDefinition { waveNumber = 14, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Splitter, count = 5, interval = 1.2f },
                new EnemySpawn { type = EnemyType.Stealth, count = 6, interval = 0.8f },
                new EnemySpawn { type = EnemyType.Healer, count = 4, interval = 1.5f },
                new EnemySpawn { type = EnemyType.Tank, count = 4, interval = 1.5f }
            }},
            // Wave 15: Final Boss
            new WaveDefinition { waveNumber = 15, spawns = new EnemySpawn[] {
                new EnemySpawn { type = EnemyType.Tank, count = 5, interval = 1f },
                new EnemySpawn { type = EnemyType.Healer, count = 3, interval = 1.5f },
                new EnemySpawn { type = EnemyType.Boss, count = 1, interval = 3f }
            }}
        };
    }
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
}

[System.Serializable]
public class WaveDefinition
{
    public int waveNumber;
    public EnemySpawn[] spawns;
}

[System.Serializable]
public class EnemySpawn
{
    public EnemyType type;
    public int count;
    public float interval;
}
