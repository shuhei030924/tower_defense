using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    public EnemyType enemyType = EnemyType.Normal;
    
    [Header("Stats (Set by type)")]
    public float speed = 1.5f;
    public int maxHealth = 20;
    public int moneyReward = 25;
    public int damageToBase = 1;
    public bool isBoss = false;
    public bool canSplit = false;
    public int splitCount = 2;
    
    private int currentHealth;
    private float baseSpeed;
    private float currentSpeed;
    private Transform targetWaypoint;
    private int waypointIndex = 0;
    private bool isSlowed = false;
    private float slowTimer = 0f;
    private float slowAmount = 1f;
    
    private SpriteRenderer spriteRenderer;
    private EnemyInfo info;
    
    // HP Bar
    private GameObject hpBarBg;
    private GameObject hpBarFill;
    private SpriteRenderer hpFillRenderer;
    
    // Healer
    private float healTimer = 0f;
    private float healInterval = 2f;
    private float healRadius = 3f;
    private int healAmount = 5;
    
    // Stealth
    private bool isVisible = true;
    private float visibilityDistance = 4f;
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        
        spriteRenderer.sortingOrder = 100;
        
        // Create fallback sprite
        if (spriteRenderer.sprite == null)
        {
            Texture2D tex = new Texture2D(32, 32);
            Color[] colors = new Color[32 * 32];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            spriteRenderer.sprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
        }
        
        CreateHPBar();
    }
    
    void Start()
    {
        ApplyEnemyType();
        currentHealth = maxHealth;
        baseSpeed = speed;
        currentSpeed = speed;
        
        if (LevelManager.Instance != null && LevelManager.Instance.waypoints != null && LevelManager.Instance.waypoints.Length > 0)
        {
            targetWaypoint = LevelManager.Instance.waypoints[0];
        }
        
        // Boss is larger
        if (isBoss)
        {
            transform.localScale = Vector3.one * 2f;
        }
    }
    
    public void Initialize(EnemyType type)
    {
        enemyType = type;
        ApplyEnemyType();
        currentHealth = maxHealth;
        baseSpeed = speed;
        currentSpeed = speed;
    }
    
    void ApplyEnemyType()
    {
        if (GameDatabase.Enemies.TryGetValue(enemyType, out info))
        {
            speed = info.speed;
            maxHealth = info.maxHealth;
            moneyReward = info.moneyReward;
            damageToBase = info.damageToBase;
            isBoss = info.isBoss;
            canSplit = info.canSplit;
            splitCount = info.splitCount;
            
            // Apply unique shape per enemy type
            ApplyEnemyShape();
        }
    }
    
    void ApplyEnemyShape()
    {
        if (spriteRenderer == null) return;
        
        int size = isBoss ? 64 : 40;
        switch (enemyType)
        {
            case EnemyType.Normal:
                // Circle - basic enemy
                spriteRenderer.sprite = SpriteGenerator.CreateCircle(size, info.color);
                break;
            case EnemyType.Speed:
                // Triangle pointing right - fast
                spriteRenderer.sprite = SpriteGenerator.CreateTriangle(size, info.color, true);
                break;
            case EnemyType.Tank:
                // Large square/diamond - heavy
                spriteRenderer.sprite = SpriteGenerator.CreateDiamond(size, info.color);
                transform.localScale = Vector3.one * 1.3f;
                break;
            case EnemyType.Healer:
                // Cross - healer
                spriteRenderer.sprite = SpriteGenerator.CreateCross(size, info.color, 0.35f);
                break;
            case EnemyType.Boss:
                // Large star - boss
                spriteRenderer.sprite = SpriteGenerator.CreateStar(size, info.color, 5);
                break;
            case EnemyType.Splitter:
                // Hexagon - splits
                spriteRenderer.sprite = SpriteGenerator.CreateHexagon(size, info.color);
                break;
            case EnemyType.Stealth:
                // Oval - sneaky
                spriteRenderer.sprite = SpriteGenerator.CreateOval(size, info.color, 1.5f);
                break;
            default:
                spriteRenderer.sprite = SpriteGenerator.CreateCircle(size, info.color);
                break;
        }
    }
    
    void CreateHPBar()
    {
        // Background
        hpBarBg = new GameObject("HPBarBg");
        hpBarBg.transform.SetParent(transform);
        hpBarBg.transform.localPosition = new Vector3(0, 0.8f, 0);
        hpBarBg.transform.localScale = new Vector3(0.8f, 0.12f, 1);
        
        SpriteRenderer bgSr = hpBarBg.AddComponent<SpriteRenderer>();
        bgSr.sprite = CreateWhiteSprite();
        bgSr.color = Color.black;
        bgSr.sortingOrder = 101;
        
        // Fill
        hpBarFill = new GameObject("HPBarFill");
        hpBarFill.transform.SetParent(hpBarBg.transform);
        hpBarFill.transform.localPosition = new Vector3(0, 0, 0);
        hpBarFill.transform.localScale = new Vector3(0.95f, 0.7f, 1);
        
        hpFillRenderer = hpBarFill.AddComponent<SpriteRenderer>();
        hpFillRenderer.sprite = CreateWhiteSprite();
        hpFillRenderer.color = Color.green;
        hpFillRenderer.sortingOrder = 102;
    }
    
    Sprite CreateWhiteSprite()
    {
        Texture2D tex = new Texture2D(16, 16);
        Color[] colors = new Color[16 * 16];
        for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
    }
    
    void Update()
    {
        Move();
        UpdateSlowEffect();
        UpdateHPBar();
        
        // Healer behavior
        if (enemyType == EnemyType.Healer)
        {
            healTimer += Time.deltaTime;
            if (healTimer >= healInterval)
            {
                HealNearbyEnemies();
                healTimer = 0f;
            }
        }
        
        // Stealth behavior
        if (enemyType == EnemyType.Stealth)
        {
            UpdateStealthVisibility();
        }
    }
    
    void Move()
    {
        if (targetWaypoint == null) return;
        
        Vector2 dir = (targetWaypoint.position - transform.position).normalized;
        float step = currentSpeed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, targetWaypoint.position, step);
        
        if (Vector2.Distance(transform.position, targetWaypoint.position) < 0.1f)
        {
            GetNextWaypoint();
        }
    }
    
    void GetNextWaypoint()
    {
        waypointIndex++;
        if (LevelManager.Instance != null && waypointIndex < LevelManager.Instance.waypoints.Length)
        {
            targetWaypoint = LevelManager.Instance.waypoints[waypointIndex];
        }
        else
        {
            ReachEnd();
        }
    }
    
    void ReachEnd()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TakeDamage(damageToBase);
        }
        
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.EnemyDestroyed();
        }
        
        Destroy(gameObject);
    }
    
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        
        // Flash red
        StartCoroutine(DamageFlash());
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    System.Collections.IEnumerator DamageFlash()
    {
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.05f);
        spriteRenderer.color = originalColor;
    }
    
    void Die()
    {
        // Give money
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMoney(moneyReward);
            GameManager.Instance.AddKill();
        }
        
        // Splitter spawns smaller enemies
        if (canSplit && splitCount > 0)
        {
            SpawnSplitEnemies();
        }
        
        // Effects
        if (EffectsManager.Instance != null)
        {
            EffectsManager.Instance.SpawnDeathEffect(transform.position, info?.color ?? Color.red);
        }
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound("enemyDeath");
        }
        
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.EnemyDestroyed();
        }
        
        Destroy(gameObject);
    }
    
    void SpawnSplitEnemies()
    {
        if (LevelManager.Instance == null) return;
        
        for (int i = 0; i < splitCount; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);
            GameObject splitEnemy = LevelManager.Instance.SpawnEnemyAt(EnemyType.Speed, transform.position + offset);
            
            if (splitEnemy != null)
            {
                Enemy enemy = splitEnemy.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.canSplit = false;
                    enemy.SetWaypointIndex(waypointIndex);
                    splitEnemy.transform.localScale = Vector3.one * 0.6f;
                }
            }
        }
    }
    
    public void ApplySlow(float amount, float duration)
    {
        isSlowed = true;
        slowAmount = amount;
        slowTimer = duration;
        currentSpeed = baseSpeed * slowAmount;
    }
    
    void UpdateSlowEffect()
    {
        if (isSlowed)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0)
            {
                isSlowed = false;
                slowAmount = 1f;
                currentSpeed = baseSpeed;
            }
        }
    }
    
    void UpdateHPBar()
    {
        if (hpBarFill != null)
        {
            float hpPercent = (float)currentHealth / maxHealth;
            hpBarFill.transform.localScale = new Vector3(0.95f * hpPercent, 0.7f, 1);
            hpBarFill.transform.localPosition = new Vector3((hpPercent - 1f) * 0.475f, 0, 0);
            
            // Color based on HP
            if (hpPercent > 0.5f)
                hpFillRenderer.color = Color.Lerp(Color.yellow, Color.green, (hpPercent - 0.5f) * 2);
            else
                hpFillRenderer.color = Color.Lerp(Color.red, Color.yellow, hpPercent * 2);
        }
    }
    
    void HealNearbyEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, healRadius);
        foreach (Collider2D hit in hits)
        {
            Enemy other = hit.GetComponent<Enemy>();
            if (other != null && other != this)
            {
                other.Heal(healAmount);
            }
        }
        
        // Visual effect
        if (EffectsManager.Instance != null)
        {
            EffectsManager.Instance.SpawnHealEffect(transform.position);
        }
    }
    
    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }
    
    void UpdateStealthVisibility()
    {
        // Find closest tower
        Tower[] towers = FindObjectsOfType<Tower>();
        float closestDist = float.MaxValue;
        
        foreach (Tower tower in towers)
        {
            float dist = Vector2.Distance(transform.position, tower.transform.position);
            if (dist < closestDist)
                closestDist = dist;
        }
        
        // Also check distance from base
        GameObject baseObj = GameObject.Find("Base");
        if (baseObj != null)
        {
            float baseDist = Vector2.Distance(transform.position, baseObj.transform.position);
            if (baseDist < closestDist)
                closestDist = baseDist;
        }
        
        isVisible = closestDist <= visibilityDistance;
        
        Color c = spriteRenderer.color;
        c.a = isVisible ? 1f : 0.2f;
        spriteRenderer.color = c;
        
        // HP bar visibility
        if (hpBarBg != null)
            hpBarBg.SetActive(isVisible);
    }
    
    public bool IsVisible => isVisible;
    
    public void SetWaypointIndex(int index)
    {
        waypointIndex = index;
        if (LevelManager.Instance != null && index < LevelManager.Instance.waypoints.Length)
        {
            targetWaypoint = LevelManager.Instance.waypoints[index];
        }
    }
}
