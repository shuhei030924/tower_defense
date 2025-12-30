using UnityEngine;
using System;
using System.IO;

[Serializable]
public class SaveData
{
    public int totalStars;
    public int[] mapStars;  // Stars per map (0-3)
    public bool[] mapsUnlocked;
    public bool[] towersUnlocked;
    public int highestWaveReached;
    public int totalEnemiesKilled;
    public int totalMoneyEarned;
    
    public SaveData()
    {
        totalStars = 0;
        mapStars = new int[4];  // 4 maps
        mapsUnlocked = new bool[4];
        mapsUnlocked[0] = true;  // First map always unlocked
        towersUnlocked = new bool[6];  // 6 tower types
        towersUnlocked[0] = true;  // Basic tower always unlocked
        towersUnlocked[1] = true;  // Sniper
        towersUnlocked[2] = true;  // MachineGun
        towersUnlocked[3] = true;  // Slow
        towersUnlocked[4] = true;  // Cannon
        towersUnlocked[5] = true;  // Tesla
        highestWaveReached = 0;
        totalEnemiesKilled = 0;
        totalMoneyEarned = 0;
    }
}

public static class SaveSystem
{
    private static string SavePath => Path.Combine(Application.persistentDataPath, "towerdefense_save.json");
    
    public static SaveData CurrentSave { get; private set; } = new SaveData();
    
    public static void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(CurrentSave, true);
            File.WriteAllText(SavePath, json);
            Debug.Log("Game saved to: " + SavePath);
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to save: " + e.Message);
        }
    }
    
    public static void Load()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                string json = File.ReadAllText(SavePath);
                CurrentSave = JsonUtility.FromJson<SaveData>(json);
                Debug.Log("Game loaded from: " + SavePath);
            }
            else
            {
                CurrentSave = new SaveData();
                Debug.Log("No save file found, starting fresh");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to load: " + e.Message);
            CurrentSave = new SaveData();
        }
        
        // Ensure all towers are unlocked (fix for old save data)
        EnsureAllTowersUnlocked();
    }
    
    static void EnsureAllTowersUnlocked()
    {
        if (CurrentSave.towersUnlocked == null || CurrentSave.towersUnlocked.Length < 6)
        {
            CurrentSave.towersUnlocked = new bool[6];
        }
        for (int i = 0; i < 6; i++)
        {
            CurrentSave.towersUnlocked[i] = true;
        }
    }
    
    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            CurrentSave = new SaveData();
            Debug.Log("Save file deleted");
        }
    }
    
    public static void AddStars(int mapIndex, int stars)
    {
        if (mapIndex >= 0 && mapIndex < CurrentSave.mapStars.Length)
        {
            int oldStars = CurrentSave.mapStars[mapIndex];
            if (stars > oldStars)
            {
                CurrentSave.totalStars += (stars - oldStars);
                CurrentSave.mapStars[mapIndex] = stars;
                
                // Check for map unlocks
                for (int i = 0; i < MapDatabase.Maps.Length; i++)
                {
                    if (CurrentSave.totalStars >= MapDatabase.Maps[i].starRequirement)
                    {
                        CurrentSave.mapsUnlocked[i] = true;
                    }
                }
                
                Save();
            }
        }
    }
    
    public static void UnlockTower(int towerIndex)
    {
        if (towerIndex >= 0 && towerIndex < CurrentSave.towersUnlocked.Length)
        {
            CurrentSave.towersUnlocked[towerIndex] = true;
            Save();
        }
    }
    
    public static void RecordStats(int waveReached, int enemiesKilled, int moneyEarned)
    {
        if (waveReached > CurrentSave.highestWaveReached)
            CurrentSave.highestWaveReached = waveReached;
        CurrentSave.totalEnemiesKilled += enemiesKilled;
        CurrentSave.totalMoneyEarned += moneyEarned;
        Save();
    }
}
