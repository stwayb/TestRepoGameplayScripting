using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusEffects : MonoBehaviour
{
    private PlayerStats playerStats;

    // Poison effect variables
    private bool isPoisoned = false;
    private int poisonCounter = 0;
    [SerializeField] private int poisonDuration = 5;
    [SerializeField] private int poisonDamage = 2;
    [SerializeField] private Image poisonIcon;
    [SerializeField] private TextMeshProUGUI poisonText;

    // Bleed effect variables
    private bool isBleeding = false;
    private int bleedCounter = 0;
    [SerializeField] private int bleedDuration = 5;
    [SerializeField] private int bleedDamage = 3;
    [SerializeField] private Image bleedIcon;
    [SerializeField] private TextMeshProUGUI bleedText;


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
                applyBleed();
                break;
            case DamageType.poison:
                applyPoison();
                break;
        }
    }

    // Poison effect methods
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
            poisonCounter += 1; // poison stack
        }
        poisonText.text = poisonCounter.ToString();
        Debug.Log("Poison effect applied!");
    }
    private void clearPoison()
    {
        isPoisoned = false;
        poisonCounter = 0;
        poisonIcon.gameObject.SetActive(false);
        poisonText.text = "";
    }

    // Bleed effect methods
    private void applyBleed()
    {
        if (!isBleeding)
        {   
            isBleeding = true;
            bleedCounter  = bleedDuration;
            bleedIcon.gameObject.SetActive(true);
        }
        else
        {
            bleedCounter += 1; // bleed stack
        }
        bleedText.text = bleedCounter.ToString();
        Debug.Log("Bleed effect applied!");
    }
    private void clearBleed()
    {
        isBleeding = false;
        bleedCounter = 0;
        bleedIcon.gameObject.SetActive(false);
        bleedText.text = "";
    }

    // ticks all active effects at the end of the player's turn
    public void playerAction()
    {
        if (isPoisoned)
        {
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

        if (isBleeding)
        {
        playerStats.decreaseHealth(bleedDamage);
        playerStats.health.setHealth(playerStats.currentHealth); // Update UI health bar
        Debug.Log("Dummy takes " + bleedDamage + " bleed damage. Remaining health: " + playerStats.getCurrentHealth());
        
        bleedCounter--;
        bleedText.text = bleedCounter.ToString();

        if (bleedCounter <= 0)
        {
            clearBleed();
            Debug.Log("Bleed effect has worn off.");
        }
    }
    }
}
