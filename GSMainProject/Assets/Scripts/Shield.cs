using UnityEngine;
using TMPro;

public class Shield : MonoBehaviour
{
    [SerializeField] private float shield;
    [SerializeField] private TextMeshProUGUI shieldText;

    void Update()
    {
        shieldText.text = shield.ToString();
    }

    public float damageReduction(float damage)
    {
        float reducedDamage = damage - (damage * (shield / 100f));
        Mathf.Round(reducedDamage);
        return reducedDamage;
    }

    public void addArmor(float amount)
    {
        shield += amount;
    }
}
