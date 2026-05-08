using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class playerAttack : MonoBehaviour, IPointerClickHandler
{
    public PlayerStats player;
    public PlayerStats enemy;
    public TextMeshProUGUI aText;
    public Damage damageScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnPointerClick(PointerEventData eventData)
    {
        int finalDamage = damageScript.dealDamage(player.attack, enemy.shield);
        if (mainManager.Instance.Stage == 5)
        {
            player.heal(999);
            mainManager.Instance.DefeatEnemy();
            aText.text = "Attack";
            enemy.takeDamage(finalDamage, StatusEffects.DamageType.normal);
            return;
        }
        
        enemy.takeDamage(finalDamage, StatusEffects.DamageType.normal);
        player.takeDamage(enemy.attack * Random.Range(1, 3), StatusEffects.DamageType.normal);
        damageScript.EndTurn();
    }

}
