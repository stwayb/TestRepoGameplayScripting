using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth;
    public int currentHealth;
    public Health health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        health.setMaxHealth(maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        health.setHealth(currentHealth);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log(currentHealth);
        }
    }
}
