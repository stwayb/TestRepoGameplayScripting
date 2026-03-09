using UnityEngine;
using TMPro;

public class Damage : MonoBehaviour
{
    public PlayerStats player;
    public PlayerStats testDummy;
    [SerializeField] private TextMeshProUGUI attackText;

    // Update is called once per frame
    void Update()
    {
        attackText.text = "Attack: " + player.attack.ToString();

        if (Input.GetKeyDown(KeyCode.J))
        {
            int finalDamage = dealDamage(player.attack, testDummy.shield);
            testDummy.takeDamage(finalDamage);
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            increaseAttack(10);
            Debug.Log("Player's attack increased by 10.");
        }
    }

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
}
