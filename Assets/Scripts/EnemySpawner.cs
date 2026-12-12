using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxEnemiesAtATime = 5;

    private float spawnTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawnEnemy();
        }
    }

    private void TrySpawnEnemy()
    {
        // Stop if no spawn points are assigned
        if (spawnPoints.Length == 0 || enemyPrefab == null) return;

        // Check how many enemies are currently alive in the scene
        int currentEnemyCount = FindObjectsByType<EnemyScript>(FindObjectsSortMode.None).Length;
        if (currentEnemyCount >= maxEnemiesAtATime) return;

        // Pick a random spawn point from your list
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform chosenSpawnPoint = spawnPoints[randomIndex];

        // Spawn the enemy at that location
        Instantiate(enemyPrefab, chosenSpawnPoint.position, Quaternion.identity);
    }
}
