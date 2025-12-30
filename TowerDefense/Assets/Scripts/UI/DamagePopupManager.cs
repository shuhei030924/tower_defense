using UnityEngine;
using System.Collections.Generic;

public class DamagePopupManager : MonoBehaviour
{
    public static DamagePopupManager Instance { get; private set; }
    
    private List<DamagePopup> activePopups = new List<DamagePopup>();
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    
    public void ShowDamage(int amount, Vector3 position, bool isCritical = false)
    {
        GameObject popup = new GameObject("DamagePopup");
        popup.transform.position = position + new Vector3(Random.Range(-0.2f, 0.2f), 0.5f, 0);
        
        TextMesh textMesh = popup.AddComponent<TextMesh>();
        textMesh.text = amount.ToString();
        textMesh.fontSize = isCritical ? 48 : 36;
        textMesh.color = isCritical ? Color.yellow : Color.white;
        textMesh.alignment = TextAlignment.Center;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.characterSize = 0.1f;
        
        MeshRenderer mr = popup.GetComponent<MeshRenderer>();
        mr.sortingOrder = 200;
        
        DamagePopup dp = popup.AddComponent<DamagePopup>();
        dp.Initialize(isCritical);
        activePopups.Add(dp);
    }
    
    public void RemovePopup(DamagePopup popup)
    {
        activePopups.Remove(popup);
    }
}

public class DamagePopup : MonoBehaviour
{
    private float lifetime = 0.8f;
    private float timer = 0f;
    private float riseSpeed = 1.5f;
    private TextMesh textMesh;
    private bool isCritical;
    
    public void Initialize(bool critical)
    {
        isCritical = critical;
        textMesh = GetComponent<TextMesh>();
        
        if (isCritical)
        {
            transform.localScale = Vector3.one * 1.5f;
        }
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        
        // Rise up
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        
        // Fade out
        if (textMesh != null)
        {
            Color c = textMesh.color;
            c.a = 1f - (timer / lifetime);
            textMesh.color = c;
        }
        
        // Scale down
        float scale = 1f - (timer / lifetime) * 0.3f;
        transform.localScale = Vector3.one * scale * (isCritical ? 1.5f : 1f);
        
        if (timer >= lifetime)
        {
            if (DamagePopupManager.Instance != null)
                DamagePopupManager.Instance.RemovePopup(this);
            Destroy(gameObject);
        }
    }
}
