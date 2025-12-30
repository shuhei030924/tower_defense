using UnityEngine;
using System.Collections.Generic;

public class Tower : MonoBehaviour
{
    [Header("Tower Settings")]
    public TowerType towerType = TowerType.Basic;
    public int level = 1;
    
    [Header("Stats (Set by type)")]
    public float range = 5f;
    public float fireRate = 1.5f;
    public int damage = 15;
    public bool isSlowTower = false;
    public float slowAmount = 0.5f;
    public bool isAreaDamage = false;
    public float areaRadius = 2f;
    
    [Header("References")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    
    private float fireCountdown = 0f;
    private Transform target;
    private List<Transform> chainTargets = new List<Transform>();
    private SpriteRenderer spriteRenderer;
    private TowerInfo info;
    
    // For Tesla chain lightning effect
    private LineRenderer lineRenderer;
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        
        spriteRenderer.sortingOrder = 50;
        
        // Create fallback sprite if needed
        if (spriteRenderer.sprite == null)
        {
            Texture2D tex = new Texture2D(32, 32);
            Color[] colors = new Color[32 * 32];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            spriteRenderer.sprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
        }
        
        // Create fire point if not assigned
        if (firePoint == null)
        {
            GameObject fp = new GameObject("FirePoint");
            fp.transform.SetParent(transform);
            fp.transform.localPosition = new Vector3(0, 0.5f, 0);
            firePoint = fp.transform;
        }
    }
    
    void Start()
    {
        ApplyTowerType();
        InvokeRepeating("UpdateTarget", 0f, 0.25f);
    }
    
    public void Initialize(TowerType type)
    {
        towerType = type;
        level = 1;
        ApplyTowerType();
    }
    
    void ApplyTowerType()
    {
        if (GameDatabase.Towers.TryGetValue(towerType, out info))
        {
            float dmgMult = info.damageMultipliers != null && level <= info.damageMultipliers.Length ? info.damageMultipliers[level-1] : 1f;
            float rngMult = info.rangeMultipliers != null && level <= info.rangeMultipliers.Length ? info.rangeMultipliers[level-1] : 1f;
            float frMult = info.fireRateMultipliers != null && level <= info.fireRateMultipliers.Length ? info.fireRateMultipliers[level-1] : 1f;
            
            range = info.range * rngMult;
            fireRate = info.fireRate * frMult;
            damage = Mathf.RoundToInt(info.damage * dmgMult);
            isSlowTower = info.isSlowTower;
            slowAmount = info.slowAmount;
            isAreaDamage = info.isAreaDamage;
            areaRadius = info.areaRadius;
            
            // Apply unique shape per tower type
            ApplyTowerShape();
            
            // Scale by level
            float scale = 1f + (level - 1) * 0.15f;
            transform.localScale = Vector3.one * scale;
            
            // Tesla tower needs LineRenderer
            if (towerType == TowerType.Tesla)
            {
                SetupLineRenderer();
            }
        }
        else
        {
            spriteRenderer.color = Color.blue;
        }
    }
    
    void ApplyTowerShape()
    {
        if (spriteRenderer == null) return;
        
        int size = 48;
        switch (towerType)
        {
            case TowerType.Basic:
                // Square with border
                spriteRenderer.sprite = SpriteGenerator.CreateCircle(size, info.color);
                break;
            case TowerType.Sniper:
                // Long triangle pointing up
                spriteRenderer.sprite = SpriteGenerator.CreateTriangle(size, info.color, true);
                break;
            case TowerType.MachineGun:
                // Hexagon
                spriteRenderer.sprite = SpriteGenerator.CreateHexagon(size, info.color);
                break;
            case TowerType.Slow:
                // Snowflake shape
                spriteRenderer.sprite = SpriteGenerator.CreateSnowflake(size, info.color);
                break;
            case TowerType.Cannon:
                // Diamond
                spriteRenderer.sprite = SpriteGenerator.CreateDiamond(size, info.color);
                break;
            case TowerType.Tesla:
                // Star
                spriteRenderer.sprite = SpriteGenerator.CreateStar(size, info.color, 6);
                break;
        }
    }
    
    void SetupLineRenderer()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        
        lineRenderer.startWidth = 0.15f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.positionCount = 0;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = new Color(0.6f, 0.2f, 1f);
        lineRenderer.endColor = new Color(1f, 1f, 0.5f);
        lineRenderer.sortingOrder = 60;
    }
    
    void UpdateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        
        foreach (GameObject enemy in enemies)
        {
            // Skip stealth enemies that aren't visible
            Enemy e = enemy.GetComponent<Enemy>();
            if (e != null && !e.IsVisible) continue;
            
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < shortestDistance && distance <= range)
            {
                shortestDistance = distance;
                nearestEnemy = enemy;
            }
        }
        
        target = nearestEnemy != null ? nearestEnemy.transform : null;
        
        // For Tesla, find chain targets
        if (towerType == TowerType.Tesla && target != null)
        {
            FindChainTargets();
        }
    }
    
    void FindChainTargets()
    {
        chainTargets.Clear();
        chainTargets.Add(target);
        
        int maxChains = 2 + level;  // More chains at higher levels
        Transform lastTarget = target;
        
        for (int i = 0; i < maxChains; i++)
        {
            Transform closest = FindClosestEnemyTo(lastTarget.position, chainTargets, 3f);
            if (closest != null)
            {
                chainTargets.Add(closest);
                lastTarget = closest;
            }
            else break;
        }
    }
    
    Transform FindClosestEnemyTo(Vector3 pos, List<Transform> exclude, float maxDist)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDist = maxDist;
        Transform closest = null;
        
        foreach (GameObject enemy in enemies)
        {
            if (exclude.Contains(enemy.transform)) continue;
            float dist = Vector2.Distance(pos, enemy.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = enemy.transform;
            }
        }
        
        return closest;
    }
    
    void Update()
    {
        if (target == null)
        {
            if (lineRenderer != null)
                lineRenderer.positionCount = 0;
            return;
        }
        
        // Rotate towards target
        Vector2 dir = target.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, angle), Time.deltaTime * 10f);
        
        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }
        
        fireCountdown -= Time.deltaTime;
    }
    
    void Shoot()
    {
        if (target == null) return;
        
        // Tesla uses chain lightning (visual only, instant damage)
        if (towerType == TowerType.Tesla)
        {
            ShootTesla();
            return;
        }
        
        // Spawn bullet
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            Bullet bullet = bulletGO.GetComponent<Bullet>();
            if (bullet != null)
            {
                bullet.damage = damage;
                bullet.isSlowBullet = isSlowTower;
                bullet.slowAmount = slowAmount;
                bullet.isAreaDamage = isAreaDamage;
                bullet.areaRadius = areaRadius;
                bullet.SetBulletType(towerType);  // Apply visual based on tower type
                bullet.Seek(target);
            }
        }
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound("shoot");
    }
    
    void ShootTesla()
    {
        // Draw chain lightning
        if (lineRenderer != null && chainTargets.Count > 0)
        {
            lineRenderer.positionCount = chainTargets.Count + 1;
            lineRenderer.SetPosition(0, transform.position);
            
            for (int i = 0; i < chainTargets.Count; i++)
            {
                if (chainTargets[i] != null)
                {
                    lineRenderer.SetPosition(i + 1, chainTargets[i].position);
                    
                    // Deal damage to each target
                    Enemy enemy = chainTargets[i].GetComponent<Enemy>();
                    if (enemy != null)
                    {
                        int chainDamage = Mathf.RoundToInt(damage * (1f - i * 0.2f));  // Damage reduces per chain
                        enemy.TakeDamage(chainDamage);
                        
                        if (DamagePopupManager.Instance != null)
                        {
                            DamagePopupManager.Instance.ShowDamage(chainDamage, chainTargets[i].position, false);
                        }
                    }
                }
            }
            
            // Flash effect
            Invoke("ClearLightning", 0.1f);
        }
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound("tesla");
    }
    
    void ClearLightning()
    {
        if (lineRenderer != null)
            lineRenderer.positionCount = 0;
    }
    
    public bool CanUpgrade()
    {
        if (info == null || level >= info.maxLevel) return false;
        int upgradeCost = GetUpgradeCost();
        return GameManager.Instance != null && GameManager.Instance.Money >= upgradeCost;
    }
    
    public int GetUpgradeCost()
    {
        if (info == null || info.upgradeCosts == null || level >= info.maxLevel) return 0;
        return info.upgradeCosts[level];
    }
    
    public void Upgrade()
    {
        if (!CanUpgrade()) return;
        
        int cost = GetUpgradeCost();
        if (GameManager.Instance.SpendMoney(cost))
        {
            level++;
            ApplyTowerType();
            
            // Flash effect
            StartCoroutine(UpgradeFlash());
            
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySound("upgrade");
        }
    }
    
    System.Collections.IEnumerator UpgradeFlash()
    {
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }
    
    public int GetSellValue()
    {
        if (info == null) return 0;
        int totalSpent = info.cost;
        for (int i = 1; i < level; i++)
        {
            if (info.upgradeCosts != null && i < info.upgradeCosts.Length)
                totalSpent += info.upgradeCosts[i];
        }
        return Mathf.RoundToInt(totalSpent * 0.6f);  // 60% refund
    }
    
    public void Sell()
    {
        int value = GetSellValue();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMoney(value);
        }
        
        // Notify the node
        Node node = GetComponentInParent<Node>();
        if (node != null)
        {
            node.ClearTower();
        }
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound("sell");
        
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
