using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Node : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Color hoverColor = Color.green;
    public Vector3 positionOffset = Vector3.zero;
    
    private SpriteRenderer sr;
    private Color originalColor;
    private GameObject currentTower;
    private bool isHovering = false;
    
    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            originalColor = sr.color;
        }
    }
    
    void Update()
    {
        // Fallback click detection using new input system
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Collider2D hit = Physics2D.OverlapPoint(mousePos);
            
            if (hit != null && hit.gameObject == gameObject)
            {
                OnNodeClicked();
            }
        }
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        OnNodeClicked();
    }
    
    void OnNodeClicked()
    {
        if (currentTower != null)
        {
            // Select existing tower for upgrade/sell
            Tower tower = currentTower.GetComponent<Tower>();
            if (tower != null && BuildManager.Instance != null)
            {
                BuildManager.Instance.SelectTower(tower);
            }
            return;
        }
        
        // Build new tower
        if (BuildManager.Instance != null && BuildManager.Instance.isBuilding)
        {
            currentTower = BuildManager.Instance.BuildTowerOn(this);
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        OnHoverEnter();
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        OnHoverExit();
    }
    
    void OnHoverEnter()
    {
        isHovering = true;
        if (sr != null && currentTower == null)
        {
            sr.color = hoverColor;
        }
    }
    
    void OnHoverExit()
    {
        isHovering = false;
        if (sr != null)
        {
            sr.color = originalColor;
        }
    }
    
    void OnMouseEnter()
    {
        OnHoverEnter();
    }
    
    void OnMouseExit()
    {
        OnHoverExit();
    }
    
    public void ClearTower()
    {
        currentTower = null;
        if (sr != null)
        {
            sr.color = originalColor;
        }
    }
    
    public bool HasTower => currentTower != null;
}
