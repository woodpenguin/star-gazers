using UnityEngine;

public class RailEnemySpawner : MonoBehaviour
{
    public RailRunner railRunner;
    public GameObject enemyPrefab;

    [Header("Enemy Prefabs")]
    public GameObject[] enemyPrefabs;

    [Header("Spawn Timing")]
    public float spawnInterval = 2f;
    private float timer;

    [Header("Spawn Position")]
    public int segmentsAhead = 3;
    public float horizontalRange = 8f;
    public float verticalRange = 4f;
    public float forwardOffset = 5f;

    void Update()
    {
        if (railRunner == null || enemyPrefab == null || enemyPrefabs.Length == 0) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        Vector3 basePoint = railRunner.GetPointAhead(segmentsAhead);
        Vector3 forward = railRunner.GetCurrentForward();
        Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
        Vector3 up = Vector3.up;

        Vector3 offset =
            right * UnityEngine.Random.Range(-horizontalRange, horizontalRange) +
            up * UnityEngine.Random.Range(-verticalRange, verticalRange) +
            forward * forwardOffset;

        Vector3 spawnPos = basePoint + offset;

        Instantiate(enemyPrefab, spawnPos, Quaternion.LookRotation(-forward, Vector3.up));

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        Debug.Log($"Spawned Enemy Type: {prefab.name}");


        Instantiate(prefab, spawnPos, Quaternion.LookRotation(-forward, Vector3.up));
    }
}