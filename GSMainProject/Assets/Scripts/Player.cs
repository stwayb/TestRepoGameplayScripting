using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    public float currentHealth;
    public Health health;
    public Shield shield;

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
        if (Input.GetKeyDown(KeyCode.B))
        {
            addArmor(10);
        }
    }

    // Method to take damage
    public void takeDamage(int damage)
    {
        float finalDamage = shield.damageReduction(damage);
        currentHealth -= finalDamage;
        health.setHealth(currentHealth);
        Debug.Log("Player took " + finalDamage + " damage.");
        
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
        health.setHealth(currentHealth);
        Debug.Log("Player healed for " + healAmount + " health.");
        
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
            Debug.Log("Player is at max health");
        }
    }

    // Method to add armor to the player
    public void addArmor(float amount)
    {
        shield.addArmor(amount);
        Debug.Log("Player's shield increased by " + amount);
    }
}
