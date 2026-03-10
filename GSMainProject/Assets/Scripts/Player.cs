using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] public int maxHealth;
    public int currentHealth;
    public int attack;
    public Health health;
    public Shield shield;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize health
        currentHealth = maxHealth;
        health.setMaxHealth(maxHealth);
    }

    // Method to handle taking damage
    public void takeDamage(int amount)
    {
        currentHealth -= amount;
        health.setHealth(currentHealth);
        Debug.Log("Test Dummy took " + amount + " damage.");
        
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Debug.Log("TestDummy is dead");
        }
    }

    // Method to heal the player
    public void heal(int healAmount)
    {
        currentHealth += healAmount;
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
        maxHealth = (int)amount;
    }

}