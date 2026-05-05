using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public StatusEffects statusEffects;
    [SerializeField] public int maxHealth;
    public int currentHealth;
    public int attack;
    public Health health;
    [SerializeField] private Slider healthBar;
    [SerializeField] public TextMeshProUGUI nameText;
    

    public Shield shield;
    public bool isPlayer = true; // Flag to identify if this is the player or an enemy
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        statusEffects = GetComponent<StatusEffects>();
        // Initialize health
        currentHealth = maxHealth;
        health.setMaxHealth(maxHealth);
    }

    public float getCurrentHealth()
    {
        return currentHealth;
    }
    public void decreaseHealth(int amount)
    {
        currentHealth -= amount;
    }
    public void increaseHealth(int amount)
    {
        currentHealth += amount;
    }

    // Method to handle taking damage
    public void takeDamage(int amount, StatusEffects.DamageType damageType)
    {
        decreaseHealth(amount);
        statusEffects.handleStatusEffects(damageType);
        
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Debug.Log("TestDummy is dead");
            mainManager.Instance.DefeatEnemy();
        }

        health.setHealth(currentHealth);
        Debug.Log("Test Dummy took " + amount + " damage.");
    }

    // Method to heal the player
    public void heal(int healAmount)
    {
        increaseHealth(healAmount);
        health.setHealth(currentHealth);
        Debug.Log("Player healed for " + healAmount + " health.");
        
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
            Debug.Log("Player is at max health");
        }
    }


    public void setAttack(float amount)
    {
        attack = (int)amount;
    }
    public void setMaxHealth(float amount)
    {
        if (!isPlayer)
        {
            healthBar.maxValue = (int)amount;
        }
        maxHealth = (int)amount;
    }
    public void setShield(float amount)
    {
        shield.setShield((int)amount);
    }


    public void setName(string name)
    {
        nameText.text = name;
    }
}