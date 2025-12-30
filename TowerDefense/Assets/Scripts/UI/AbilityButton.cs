using UnityEngine;
using UnityEngine.UI;

public class AbilityButton : MonoBehaviour
{
    public AbilityType abilityType;
    public Image cooldownOverlay;
    
    private Button button;
    
    void Start()
    {
        button = GetComponent<Button>();
        
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
        
        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = 0;
        }
    }
    
    void Update()
    {
        if (GameManager.Instance != null && cooldownOverlay != null)
        {
            float remaining = GameManager.Instance.GetAbilityCooldown(abilityType);
            float max = GameManager.Instance.GetAbilityMaxCooldown(abilityType);
            
            cooldownOverlay.fillAmount = remaining / max;
            button.interactable = remaining <= 0;
        }
    }
    
    void OnClick()
    {
        if (GameManager.Instance == null) return;
        
        if (abilityType == AbilityType.Airstrike)
        {
            // Use mouse position for airstrike
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            GameManager.Instance.UseAbility(abilityType, mousePos);
        }
        else
        {
            GameManager.Instance.UseAbility(abilityType);
        }
    }
}
