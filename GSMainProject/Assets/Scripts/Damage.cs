using UnityEngine;
using TMPro;

public class Damage : MonoBehaviour
{
    public PlayerStats player;
    public PlayerStats enemy;

    // Update is called once per frame
    void Update()
    {
        // Normal attack
        if (Input.GetKeyDown(KeyCode.J))
        {
            int finalDamage = dealDamage(player.attack, enemy.shield);
            enemy.takeDamage(finalDamage, StatusEffects.DamageType.normal);
            EndTurn();
        }
        // Apply Poison
        if (Input.GetKeyDown(KeyCode.P))
        {
            // apply poison
            int finalDamage = dealDamage(player.attack, enemy.shield);
            enemy.takeDamage(finalDamage, StatusEffects.DamageType.poison);
            EndTurn();
        }
        // Apply Bleed
        if (Input.GetKeyDown(KeyCode.B))
        {
            // apply bleed
            int finalDamage = dealDamage(player.attack, enemy.shield);
            enemy.takeDamage(finalDamage, StatusEffects.DamageType.bleed);
            EndTurn();
        }
        // Increase Attack
        if (Input.GetKeyDown(KeyCode.M))
        {
            increaseAttack(10);
            Debug.Log("Player's attack increased by 10.");
        }
    }
    // MOVE ESLE

    // Method to calculate and deal damage, considering the target's shield
    public int dealDamage(int amount, Shield targetShield)
    {
        int finalDamage = Mathf.RoundToInt(targetShield.damageReduction(amount));
        Debug.Log("Player dealt " + finalDamage + " damage.");
        return finalDamage;
    }

    // Method to increase the player's attack stat
    public void increaseAttack(int amount)
    {
        player.attack += amount;
    }
    public void EndTurn()
    {
        enemy.statusEffects.playerAction();
    }
}