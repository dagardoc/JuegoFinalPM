using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public float spawnInterval = 3f;
    public int minEnemies = 2;
    public int maxEnemies = 3;

    public float spawnRadius = 6f;
    public float minDistance = 3f;

    public int maxEnemiesOnMap = 10; // Límite máximo de enemigos vivos

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemies), 2f, spawnInterval);
    }

    void SpawnEnemies()
    {
        if (player == null || enemyPrefab == null) return;

        // Contar enemigos actuales
        int enemiesAlive = GameObject.FindGameObjectsWithTag("Enemy").Length;

        if (enemiesAlive >= maxEnemiesOnMap) return;

        int numToSpawn = Random.Range(minEnemies, maxEnemies + 1);

        // Ajusta si pasarías el límite
        if (enemiesAlive + numToSpawn > maxEnemiesOnMap)
        {
            numToSpawn = maxEnemiesOnMap - enemiesAlive;
        }

        for (int i = 0; i < numToSpawn; i++)
        {
            Vector2 spawnPos = Vector2.zero;
            int attempts = 0;

            do
            {
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                spawnPos = (Vector2)player.position + randomDir * spawnRadius;
                attempts++;
            }
            while (Vector2.Distance(spawnPos, player.position) < minDistance && attempts < 10);

            GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            enemy.tag = "Enemy"; // Muy importante para contar los enemigos
        }
    }
}