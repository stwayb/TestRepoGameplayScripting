using UnityEngine;

public class EnemyBoss : MonoBehaviour
{
    public string enemyBoss;
    private float health = 200f;
    public float bossDamage = 20f;
    public float bossDefense = 10f;
    public float bossHealth;

    void Start()
    {
        float bossHealth = health * bossDefense;
    }

    void TakeDamage()
    {
        //enemyHealth -= playerAttack; //player attack is place holder for now
    }

    // Update is called once per frame
    void Death()
    {
        if (bossHealth <= 0)
        {
            Destroy(gameObject);
        }

    }
}

