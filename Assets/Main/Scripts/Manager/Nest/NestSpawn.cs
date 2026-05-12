using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class NestSpawn : MonoBehaviour
{
    [Header("Настройки спавна")]
    [SerializeField] private GameObject objectToSpawn; // Объект для спавна
    [SerializeField] private int spawnCount; // Количество объектов для спавна
    [SerializeField] private float minDistanceBetweenSpawned; // Минимальное расстояние между объектами

    [Header("Границы карты")]
    [SerializeField] private Vector2 minSpawnArea;
    [SerializeField] private Vector2 maxSpawnArea;
    [SerializeField] private float yPosition = 0f;

    [Header("Визуализация")]
    [SerializeField] private bool showDebugGizmos = true;
    [SerializeField] private Color spawnAreaColor = new Color(0, 1, 0, 0.3f);

    private List<Vector3> spawnedPositions = new List<Vector3>();
    private List<AvoidanceZone> avoidanceZones = new List<AvoidanceZone>();

    void Start()
    {
        FindAllAvoidanceZones();

        StartCoroutine(SpawnObjects());
    }

    void FindAllAvoidanceZones()
    {
        avoidanceZones.Clear();
        AvoidanceZone[] zones = FindObjectsByType<AvoidanceZone>(FindObjectsSortMode.None);
        avoidanceZones.AddRange(zones);
    }

    public IEnumerator SpawnObjects()
    {
        spawnedPositions.Clear();
        int maxAttempts = spawnCount * 100;
        int attempts = 0;
        int successfullySpawned = 0;

        while (successfullySpawned < spawnCount && attempts < maxAttempts)
        {
            Vector3 randomPosition = GetRandomPosition();

            if (IsPositionValid(randomPosition))
            {
                SpawnObjectAtPosition(randomPosition);
                spawnedPositions.Add(randomPosition);
                successfullySpawned++;

                yield return null;
            }

            attempts++;
        }

        if (successfullySpawned < spawnCount)
        {
            Debug.LogWarning($"NestSpawn: Удалось спавнить только {successfullySpawned} из {spawnCount} объектов.");
        }
    }

    Vector3 GetRandomPosition()
    {
        float x = Random.Range(minSpawnArea.x, maxSpawnArea.x);
        float z = Random.Range(minSpawnArea.y, maxSpawnArea.y);
        return new Vector3(x, yPosition, z);
    }

    bool IsPositionValid(Vector3 position)
    {
        // Проверка на расстояние между уже спавнеными объектами
        foreach (Vector3 spawnedPos in spawnedPositions)
        {
            if (Vector3.Distance(position, spawnedPos) < minDistanceBetweenSpawned)
            {
                return false;
            }
        }

        // Проверка на зоны избегания
        foreach (AvoidanceZone zone in avoidanceZones)
        {
            if (zone != null && zone.IsPointInsideZone(position))
            {
                return false;
            }
        }

        return true;
    }

    void SpawnObjectAtPosition(Vector3 position)
    {
        GameObject spawnedObj = Instantiate(objectToSpawn, position, Quaternion.identity);
        spawnedObj.transform.SetParent(transform);
    }

    void OnDrawGizmos()
    {
        if (!showDebugGizmos) return;

        // Рисуем область спавна
        Gizmos.color = spawnAreaColor;
        Vector3 center = new Vector3((minSpawnArea.x + maxSpawnArea.x) / 2, yPosition,
                                     (minSpawnArea.y + maxSpawnArea.y) / 2);
        Vector3 size = new Vector3(maxSpawnArea.x - minSpawnArea.x, 0.1f,
                                   maxSpawnArea.y - minSpawnArea.y);
        Gizmos.DrawCube(center, size);

        // Рисуем границы области спавна
        Gizmos.color = Color.green;
        Vector3 topLeft = new Vector3(minSpawnArea.x, yPosition, minSpawnArea.y);
        Vector3 topRight = new Vector3(maxSpawnArea.x, yPosition, minSpawnArea.y);
        Vector3 bottomLeft = new Vector3(minSpawnArea.x, yPosition, maxSpawnArea.y);
        Vector3 bottomRight = new Vector3(maxSpawnArea.x, yPosition, maxSpawnArea.y);

        Gizmos.DrawLine(topLeft, topRight);
        Gizmos.DrawLine(topRight, bottomRight);
        Gizmos.DrawLine(bottomRight, bottomLeft);
        Gizmos.DrawLine(bottomLeft, topLeft);
    }
}