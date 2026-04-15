using UnityEngine;
using UnityEngine.EventSystems;

public class playerAttack : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public PlayerStats player;
    public PlayerStats enemy;
    public EnemyScript enemyHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnPointerClick(PointerEventData eventData)
    {
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            int finalDamage = dealDamage(player.attack, enemy.shield);
            enemy.takeDamage(finalDamage, StatusEffects.DamageType.normal);
            endOfPlayerAction();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Pointer Enter");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Pointer Exit");
    }
}
