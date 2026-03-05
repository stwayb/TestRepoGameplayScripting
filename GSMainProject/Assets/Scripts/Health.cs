using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{

    public Slider healthBar;
    public TextMeshProUGUI healthText;

    public void setMaxHealth(int health)
    {
        healthBar.maxValue = health;
        healthBar.value = health;
    }

    public void setHealth(int health)
    {
        healthBar.value = health;
        healthText.text = health.ToString() + "/" + healthBar.maxValue.ToString();
    }
}
