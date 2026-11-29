using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthBar;
    public PlayerData playerData;
    public TextMeshProUGUI HealthStatus;

    private void Awake()
    {
        healthBar = GetComponent<Slider>();
    }
    private void Start()
    {
        healthBar.maxValue = playerData.MaxHealth > 0 ? playerData.MaxHealth : 100f;
        healthBar.minValue = 0f;
        
    }
    private void Update()
    {
        if (healthBar != null && playerData != null)
        {
            healthBar.maxValue = playerData.MaxHealth;
            healthBar.value = playerData.Health;
            HealthStatus.text = playerData.Health + "/" + playerData.MaxHealth;
        }
    }
}
