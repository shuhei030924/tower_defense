using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 15f;
    public int damage = 10;
    public bool isSlowBullet = false;
    public float slowAmount = 0.5f;
    public float slowDuration = 2f;
    public bool isAreaDamage = false;
    public float areaRadius = 2f;
    public TowerType sourceTowerType = TowerType.Basic;
    
    private Transform target;
    private Vector3 lastKnownPosition;
    private SpriteRenderer spriteRenderer;
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        
        spriteRenderer.sortingOrder = 75;
        
        if (spriteRenderer.sprite == null)
        {
            Texture2D tex = new Texture2D(8, 8);
            Color[] colors = new Color[8 * 8];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            spriteRenderer.sprite = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8);
        }
        
        spriteRenderer.color = Color.yellow;
        transform.localScale = new Vector3(0.3f, 0.3f, 1f);
    }
    
    public void SetBulletType(TowerType towerType)
    {
        sourceTowerType = towerType;
        ApplyBulletVisual();
    }
    
    void ApplyBulletVisual()
    {
        if (spriteRenderer == null) return;
        
        switch (sourceTowerType)
        {
            case TowerType.Basic:
                spriteRenderer.sprite = SpriteGenerator.CreateCircle(16, Color.yellow);
                transform.localScale = Vector3.one * 0.3f;
                break;
            case TowerType.Sniper:
                spriteRenderer.sprite = SpriteGenerator.CreateBullet(20, new Color(1f, 0.5f, 0f));
                transform.localScale = Vector3.one * 0.4f;
                break;
            case TowerType.MachineGun:
                spriteRenderer.sprite = SpriteGenerator.CreateCircle(12, new Color(1f, 1f, 0.5f));
                transform.localScale = Vector3.one * 0.2f;
                break;
            case TowerType.Slow:
                spriteRenderer.sprite = SpriteGenerator.CreateSnowflake(20, Color.cyan);
                transform.localScale = Vector3.one * 0.35f;
                break;
            case TowerType.Cannon:
                spriteRenderer.sprite = SpriteGenerator.CreateCannonball(24, new Color(0.3f, 0.3f, 0.3f));
                transform.localScale = Vector3.one * 0.5f;
                break;
            case TowerType.Tesla:
                // Tesla doesn't use bullets, uses line renderer
                break;
        }
    }
    
    public void Seek(Transform _target)
    {
        target = _target;
        if (target != null)
            lastKnownPosition = target.position;
    }
    
    void Update()
    {
        if (target == null)
        {
            // Move to last known position then destroy
            transform.position = Vector3.MoveTowards(transform.position, lastKnownPosition, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, lastKnownPosition) < 0.1f)
            {
                if (isAreaDamage)
                {
                    DealAreaDamage(lastKnownPosition);
                }
                Destroy(gameObject);
            }
            return;
        }
        
        lastKnownPosition = target.position;
        Vector3 dir = target.position - transform.position;
        float distThisFrame = speed * Time.deltaTime;
        
        if (dir.magnitude <= distThisFrame)
        {
            HitTarget();
            return;
        }
        
        transform.position += dir.normalized * distThisFrame;
        
        // Rotate bullet towards target
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    
    void HitTarget()
    {
        if (isAreaDamage)
        {
            DealAreaDamage(target.position);
        }
        else
        {
            Enemy enemy = target.GetComponent<Enemy>();
            if (enemy != null)
            {
                if (isSlowBullet)
                {
                    enemy.ApplySlow(slowAmount, slowDuration);
                }
                else
                {
                    enemy.TakeDamage(damage);
                    
                    // Show damage popup
                    if (DamagePopupManager.Instance != null)
                    {
                        DamagePopupManager.Instance.ShowDamage(damage, target.position, false);
                    }
                }
            }
        }
        
        Destroy(gameObject);
    }
    
    void DealAreaDamage(Vector3 center)
    {
        // Visual effect
        if (EffectsManager.Instance != null)
        {
            EffectsManager.Instance.SpawnExplosion(center, areaRadius);
        }
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, areaRadius);
        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                // Damage falls off with distance
                float dist = Vector2.Distance(center, hit.transform.position);
                float falloff = 1f - (dist / areaRadius) * 0.5f;
                int areaDamage = Mathf.RoundToInt(damage * falloff);
                
                enemy.TakeDamage(areaDamage);
                
                if (DamagePopupManager.Instance != null)
                {
                    DamagePopupManager.Instance.ShowDamage(areaDamage, hit.transform.position, false);
                }
            }
        }
    }
}
