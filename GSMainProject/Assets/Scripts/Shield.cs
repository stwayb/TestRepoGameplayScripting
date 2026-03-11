using UnityEngine;
using TMPro;

public class Shield : MonoBehaviour
{
    public PlayerStats player;
    [SerializeField] private int shield;
    [SerializeField] private TextMeshProUGUI shieldText;
    [SerializeField] private bool isPlayer;
    void Update()
    {
        shieldText.text = shield.ToString();
        if (isPlayer && Input.GetKeyDown(KeyCode.K))
        {
            addArmor(10);
            Debug.Log("Player's shield increased by 10.");
        }
        else if (!isPlayer && Input.GetKeyDown(KeyCode.U))
        {
            addArmor(10);
            Debug.Log("Test Dummy's shield increased by 10.");
        }
    }

    // Method to calculate damage reduction based on the shield value
    public float damageReduction(int damage)
    {
        int reducedDamage = Mathf.RoundToInt(damage - (damage * (shield / 100f)));
        return reducedDamage;
    }

    // Method to add armor to the shield
    public void addArmor(int amount)
    {
        shield += amount;
    }

    public void setShield(float amount)
    {
        shield = (int)amount;
    }
}
