using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject powerupPrefab;
    public int enemyCount;
    public int waveCount = 1;
    public GameObject player;

    [SerializeField] private float spawnRangeX = 10.0f;
    [SerializeField] private float spawnZMin = 15.0f;
    [SerializeField] private float spawnZMax = 25.0f;
    [SerializeField] private float enemyBaseSpeed = 1.0f;
    [SerializeField] private float enemySpeedIncrease = 0.5f;
    private bool waveSpawned;

    private void Start() => SpawnEnemyWave(waveCount);

    private void Update()
    {
        enemyCount = FindObjectsByType<EnemyX>(FindObjectsSortMode.None).Length;
        if (waveSpawned && enemyCount == 0) SpawnEnemyWave(waveCount);
    }

    private Vector3 GenerateSpawnPosition()
    {
        return new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, Random.Range(spawnZMin, spawnZMax));
    }

    private void SpawnEnemyWave(int enemiesToSpawn)
    {
        Vector3 powerupSpawnOffset = new Vector3(0, 0, -15);
        Instantiate(powerupPrefab, GenerateSpawnPosition() + powerupSpawnOffset, powerupPrefab.transform.rotation);
        float speedForWave = enemyBaseSpeed + (waveCount - 1) * enemySpeedIncrease;
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
            EnemyX enemyX = enemy.GetComponent<EnemyX>();
            if (enemyX != null) enemyX.speed = speedForWave;
        }
        waveSpawned = true;
        waveCount++;
        ResetPlayerPosition();
    }

    private void ResetPlayerPosition()
    {
        if (player == null) return;
        player.transform.position = new Vector3(0, 1, -7);
        Rigidbody body = player.GetComponent<Rigidbody>();
        if (body == null) return;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }
}
