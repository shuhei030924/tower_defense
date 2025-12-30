using UnityEngine;
using System.Collections.Generic;

public class EffectsManager : MonoBehaviour
{
    public static EffectsManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    
    public void SpawnDeathEffect(Vector3 position, Color color)
    {
        // Create particle burst
        for (int i = 0; i < 8; i++)
        {
            GameObject particle = CreateParticle(position, color);
            Particle p = particle.AddComponent<Particle>();
            
            float angle = i * (360f / 8f) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            p.Initialize(dir * 3f, 0.5f);
        }
    }
    
    public void SpawnExplosion(Vector3 position, float radius)
    {
        // Explosion ring
        GameObject ring = new GameObject("ExplosionRing");
        ring.transform.position = position;
        
        SpriteRenderer sr = ring.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = new Color(1f, 0.5f, 0f, 0.8f);
        sr.sortingOrder = 150;
        
        ExplosionRing er = ring.AddComponent<ExplosionRing>();
        er.Initialize(radius);
        
        // Particles
        for (int i = 0; i < 12; i++)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            
            GameObject particle = CreateParticle(position, new Color(1f, 0.3f, 0f));
            Particle p = particle.AddComponent<Particle>();
            p.Initialize(dir * Random.Range(2f, 5f), 0.6f);
        }
    }
    
    public void SpawnHealEffect(Vector3 position)
    {
        // Green cross/plus particles rising up
        for (int i = 0; i < 4; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-0.5f, 0.5f), 0, 0);
            GameObject particle = CreateParticle(position + offset, Color.green);
            particle.transform.localScale = Vector3.one * 0.2f;
            
            Particle p = particle.AddComponent<Particle>();
            p.Initialize(Vector2.up * 2f, 0.8f);
        }
    }
    
    public void SpawnFreezeEffect()
    {
        // Screen flash
        GameObject flash = new GameObject("FreezeFlash");
        flash.transform.position = Camera.main.transform.position + Vector3.forward * 5f;
        
        SpriteRenderer sr = flash.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite();
        sr.color = new Color(0.5f, 0.8f, 1f, 0.3f);
        sr.sortingOrder = 500;
        flash.transform.localScale = new Vector3(50, 50, 1);
        
        ScreenFlash sf = flash.AddComponent<ScreenFlash>();
        sf.Initialize(0.5f);
    }
    
    GameObject CreateParticle(Vector3 position, Color color)
    {
        GameObject particle = new GameObject("Particle");
        particle.transform.position = position;
        particle.transform.localScale = Vector3.one * 0.15f;
        
        SpriteRenderer sr = particle.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite();
        sr.color = color;
        sr.sortingOrder = 150;
        
        return particle;
    }
    
    Sprite CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(16, 16);
        Color[] colors = new Color[16 * 16];
        for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
    }
    
    Sprite CreateCircleSprite()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        Color[] colors = new Color[size * size];
        
        float center = size / 2f;
        float radius = size / 2f - 2f;
        float thickness = 4f;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                if (dist > radius - thickness && dist < radius)
                    colors[y * size + x] = Color.white;
                else
                    colors[y * size + x] = Color.clear;
            }
        }
        
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}

public class Particle : MonoBehaviour
{
    private Vector2 velocity;
    private float lifetime;
    private float timer;
    private SpriteRenderer sr;
    
    public void Initialize(Vector2 vel, float life)
    {
        velocity = vel;
        lifetime = life;
        sr = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        transform.position += (Vector3)velocity * Time.deltaTime;
        velocity *= 0.95f;  // Slow down
        
        if (sr != null)
        {
            Color c = sr.color;
            c.a = 1f - (timer / lifetime);
            sr.color = c;
        }
        
        if (timer >= lifetime)
            Destroy(gameObject);
    }
}

public class ExplosionRing : MonoBehaviour
{
    private float targetRadius;
    private float duration = 0.3f;
    private float timer;
    private SpriteRenderer sr;
    
    public void Initialize(float radius)
    {
        targetRadius = radius;
        sr = GetComponent<SpriteRenderer>();
        transform.localScale = Vector3.zero;
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        float t = timer / duration;
        
        transform.localScale = Vector3.one * targetRadius * 2f * t;
        
        if (sr != null)
        {
            Color c = sr.color;
            c.a = 0.8f * (1f - t);
            sr.color = c;
        }
        
        if (timer >= duration)
            Destroy(gameObject);
    }
}

public class ScreenFlash : MonoBehaviour
{
    private float duration;
    private float timer;
    private SpriteRenderer sr;
    
    public void Initialize(float dur)
    {
        duration = dur;
        sr = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        
        if (sr != null)
        {
            Color c = sr.color;
            c.a = 0.3f * (1f - timer / duration);
            sr.color = c;
        }
        
        if (timer >= duration)
            Destroy(gameObject);
    }
}
