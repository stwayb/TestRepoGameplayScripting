using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusEffects : MonoBehaviour
{
    private PlayerStats playerStats;
    private bool isPoisoned = false;
    private int poisonCounter = 0;
    [SerializeField] private int poisonDuration = 5;
    [SerializeField] private int poisonDamage = 2;
    [SerializeField] private Image poisonIcon;
    [SerializeField] private TextMeshProUGUI poisonText;

    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    public enum DamageType
    {
        normal,
        bleed,
        poison
    }

    public void handleStatusEffects(DamageType damageType)
    {
        switch (damageType)
        {
            case DamageType.normal:
                // No additional effects for normal damage
                break;
            case DamageType.bleed:
                // Example: Apply a bleeding effect
                Debug.Log("Bleeding effect applied! Taking damage over time.");
                break;
            case DamageType.poison:
                applyPoison();
                break;
        }
    }

    private void applyPoison()
    {
        if (!isPoisoned)
        {   
            isPoisoned = true;
            poisonCounter  = poisonDuration;
            poisonIcon.gameObject.SetActive(true);
        }
        else
        {
            poisonCounter += 1; // posion stack
        }
        poisonText.text = poisonCounter.ToString();
        Debug.Log("Poison effect applied!");
    }
    public void playerAction()
    {
        if (!isPoisoned) return;

        playerStats.decreaseHealth(poisonDamage);
        playerStats.health.setHealth(playerStats.currentHealth); // Update UI health bar
        Debug.Log("Dummy takes " + poisonDamage + " poison damage. Remaining health: " + playerStats.getCurrentHealth());
        
        poisonCounter--;
        poisonText.text = poisonCounter.ToString();

        if (poisonCounter <= 0)
        {
            clearPoison();
            Debug.Log("Poison effect has worn off.");
        }
    }
    private void clearPoison()
    {
        isPoisoned = false;
        poisonCounter = 0;
        poisonIcon.gameObject.SetActive(false);
        poisonText.text = "";
    }
}
