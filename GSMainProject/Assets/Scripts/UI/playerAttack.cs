using UnityEngine;
using UnityEngine.EventSystems;

public class playerAttack : MonoBehaviour, IPointerClickHandler
{
    public PlayerStats player;
    public PlayerStats enemy;
    public Damage damageScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnPointerClick(PointerEventData eventData)
    {
        int finalDamage = damageScript.dealDamage(player.attack, enemy.shield);
        enemy.takeDamage(finalDamage, StatusEffects.DamageType.normal);
        damageScript.EndTurn();
    }
}
