using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{
    public PlayerStats playerStats;
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private bool isPlayer;

    void Update()
    {
        healthText.text = healthBar.value.ToString() + "/" + healthBar.maxValue.ToString();

        // Input handling for health-related actions
        if (playerStats != null)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Debug.Log(playerStats.currentHealth);
            }
            if (isPlayer && Input.GetKeyDown(KeyCode.H))
            {
                playerStats.heal(10);
            }
        }
    }

    // Method to set the maximum health and initialize the health bar
    public void setMaxHealth(int health)
    {
        healthBar.maxValue = health;
        healthBar.value = health;
    }

    // Method to update the current health on the health bar
    public void setHealth(int health)
    {
        healthBar.value = health;
    }
}
