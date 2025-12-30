using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Map Settings")]
    public Transform[] waypoints;
    public Transform spawnPoint;
    public MapType currentMap = MapType.Grassland;

    [Header("Wave Settings")]
    public float timeBetweenWaves = 10f;
    public int totalWaves = 15;

    public event Action<int> OnWaveChanged;
    public event Action<WaveDefinition> OnWavePreview;

    private float countdown = 5f;
    private int waveIndex = 0;
    private int enemiesAlive = 0;
    private bool isSpawning = false;
    private bool isWaitingForWave = true;
    
    private WaveDefinition[] waveDefinitions;
    private Dictionary<EnemyType, GameObject> enemyPrefabs = new Dictionary<EnemyType, GameObject>();

    public int WaveIndex => waveIndex;
    public int EnemiesAlive => enemiesAlive;
    public bool IsSpawning => isSpawning;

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
        waveDefinitions = GameDatabase.GetWaveDefinitions();
        totalWaves = waveDefinitions.Length;
        CreateEnemyPrefabs();
        
        // Preview first wave
        if (waveDefinitions.Length > 0)
        {
            OnWavePreview?.Invoke(waveDefinitions[0]);
        }
    }
    
    void CreateEnemyPrefabs()
    {
        // Create base enemy prefab template
        foreach (EnemyType type in Enum.GetValues(typeof(EnemyType)))
        {
            GameObject prefab = new GameObject("Enemy_" + type.ToString());
            prefab.SetActive(false);
            
            SpriteRenderer sr = prefab.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 100;
            Texture2D tex = new Texture2D(32, 32);
            Color[] colors = new Color[32 * 32];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
            
            BoxCollider2D col = prefab.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            
            prefab.tag = "Enemy";
            
            Enemy enemy = prefab.AddComponent<Enemy>();
            enemy.enemyType = type;
            
            prefab.transform.SetParent(transform);
            enemyPrefabs[type] = prefab;
        }
    }

    private void Update()
    {
        if (isSpawning) return;
        if (GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.IsVictory)) return;

        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            countdown = timeBetweenWaves;
        }

        countdown -= Time.deltaTime;
    }

    IEnumerator SpawnWave()
    {
        isSpawning = true;
        waveIndex++;
        OnWaveChanged?.Invoke(waveIndex);
        Debug.Log("Wave " + waveIndex + " Incoming!");
        
        // Preview next wave
        if (waveIndex < waveDefinitions.Length)
        {
            OnWavePreview?.Invoke(waveDefinitions[waveIndex]);
        }

        if (waveIndex <= waveDefinitions.Length)
        {
            WaveDefinition wave = waveDefinitions[waveIndex - 1];
            foreach (var spawn in wave.spawns)
            {
                for (int i = 0; i < spawn.count; i++)
                {
                    SpawnEnemy(spawn.type);
                    yield return new WaitForSeconds(spawn.interval);
                }
            }
        }

        isSpawning = false;

        // Check for victory after last wave
        if (waveIndex >= totalWaves)
        {
            yield return new WaitForSeconds(2f);
            CheckVictory();
        }
    }

    void SpawnEnemy(EnemyType type)
    {
        if (spawnPoint == null) return;
        
        if (enemyPrefabs.TryGetValue(type, out GameObject prefab))
        {
            GameObject enemyGO = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
            enemyGO.SetActive(true);
            
            Enemy enemy = enemyGO.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Initialize(type);
            }
            
            enemiesAlive++;
        }
    }
    
    public GameObject SpawnEnemyAt(EnemyType type, Vector3 position)
    {
        if (enemyPrefabs.TryGetValue(type, out GameObject prefab))
        {
            GameObject enemyGO = Instantiate(prefab, position, Quaternion.identity);
            enemyGO.SetActive(true);
            
            Enemy enemy = enemyGO.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Initialize(type);
            }
            
            enemiesAlive++;
            return enemyGO;
        }
        return null;
    }

    public void EnemyDestroyed()
    {
        enemiesAlive--;
        if (waveIndex >= totalWaves && enemiesAlive <= 0)
        {
            CheckVictory();
        }
    }

    void CheckVictory()
    {
        if (enemiesAlive <= 0 && GameManager.Instance != null)
        {
            GameManager.Instance.Victory();
        }
    }
    
    public WaveDefinition GetNextWavePreview()
    {
        if (waveIndex < waveDefinitions.Length)
        {
            return waveDefinitions[waveIndex];
        }
        return null;
    }
    
    public string GetWavePreviewText()
    {
        WaveDefinition next = GetNextWavePreview();
        if (next == null) return "FINAL WAVE!";
        
        string text = "Next: ";
        Dictionary<EnemyType, int> counts = new Dictionary<EnemyType, int>();
        
        foreach (var spawn in next.spawns)
        {
            if (counts.ContainsKey(spawn.type))
                counts[spawn.type] += spawn.count;
            else
                counts[spawn.type] = spawn.count;
        }
        
        List<string> parts = new List<string>();
        foreach (var kvp in counts)
        {
            parts.Add(kvp.Value + "x " + kvp.Key.ToString());
        }
        
        return text + string.Join(", ", parts);
    }
}
