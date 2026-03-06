using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{

    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;

    void Update()
    {
        healthText.text = healthBar.value.ToString() + "/" + healthBar.maxValue.ToString();
    }

    public void setMaxHealth(float health)
    {
        healthBar.maxValue = health;
        healthBar.value = health;
    }

    public void setHealth(float health)
    {
        healthBar.value = health;
    }
}
