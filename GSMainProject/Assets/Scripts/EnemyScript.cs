using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    public string enemy;
    private float health = 100f;
    public float enemyDamage = 10f;
    public float enemyDefense = 5f;
    public float enemyHealth;

    void Start()
    {
        float enemyHealth = health * enemyDefense;
    }

    public void TakeDamage()
    {
        //enemyHealth -= playerAttack; //player attack is place holder for now
    }

    // Update is called once per frame
    void Death()
    {
        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
        }

    }
}
