using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject bossPrefab; // Drag boss prefab here in Inspector
    public Transform spawnPoint;  // Where the boss should appear
    private int killCount = 0;
    private bool bossSpawned = false;

    public void EnemyKilled()
    {
        killCount++;
        Debug.Log("Kills: " + killCount);

        if (killCount >= 5 && !bossSpawned)
        {
            SpawnBoss();
        }
    }

    void SpawnBoss()
    {
        bossSpawned = true;
        Instantiate(bossPrefab, spawnPoint.position, Quaternion.identity);
    }
}
