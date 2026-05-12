using System.Collections.Generic;
using UnityEngine;

public class ZombieNestSpawner : MonoBehaviour
{
    [Header("Zombies")]
    [SerializeField] private GameObject[] normalZombies;
    [SerializeField] private GameObject bossZombie;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval;
    [SerializeField] private int maxAliveZombies;
    [SerializeField] private float spawnRadius;

    [Header("Boss Settings")]
    [SerializeField, Range(0, 100)] private int bossSpawnChance;

    private float timer;
    private float cleanupTimer;
    private const float CLEANUP_INTERVAL = 1f;
    private List<GameObject> aliveZombies = new List<GameObject>();

    private void Start()
    {
        if (NestManager.Instance != null)
            NestManager.Instance.AddNest(this);
    }

    private void OnDestroy()
    {
        if (NestManager.Instance != null)
            NestManager.Instance.RemoveNest(this);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        cleanupTimer += Time.deltaTime;

        if (cleanupTimer >= CLEANUP_INTERVAL)
        {
            aliveZombies.RemoveAll(z => z == null);
            cleanupTimer = 0f;
        }

        if (timer >= spawnInterval && aliveZombies.Count < maxAliveZombies)
        {
            SpawnZombie();
            timer = 0f;
        }
    }

    private void SpawnZombie()
    {
        Vector3 randomOffset = Random.insideUnitSphere * spawnRadius;
        randomOffset.y = 0;
        Vector3 spawnPos = transform.position + randomOffset;

        GameObject zombieToSpawn;

        // шанс на босса
        if (bossZombie != null && Random.Range(0, 100) < bossSpawnChance)
        {
            zombieToSpawn = bossZombie;
        }
        else
        {
            zombieToSpawn = normalZombies[Random.Range(0, normalZombies.Length)];
        }

        GameObject zombie = Instantiate(zombieToSpawn, spawnPos, Quaternion.identity);
        aliveZombies.Add(zombie);
    }
}