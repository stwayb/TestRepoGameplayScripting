using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth;
    public int currentHealth;
    public Health health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize health
        currentHealth = maxHealth;
        health.setMaxHealth(maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        health.setHealth(currentHealth);

        // Debugging code to test health changes
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log(currentHealth);
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            heal(10);
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            takeDamage(10);
        }
    }

    // Method to take damage
    public void takeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Debug.Log("Player is dead");
        }
    }

    // Method to heal the player
    public void heal(int healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
            Debug.Log("Player is at max health");
        }
    }
}
