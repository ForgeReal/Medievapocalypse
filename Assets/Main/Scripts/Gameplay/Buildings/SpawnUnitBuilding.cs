using UnityEngine;

public class SpawnUnitBuilding : InteractBuildings
{
    [SerializeField] private GameObject unitPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private int maxUnit;

    private int countUnit = 0;
    private float cooldawnTimer = 0;

    private void Update()
    {
        cooldawnTimer += Time.deltaTime;

        if (cooldawnTimer >= cooldown)
        {
            if (maxUnit > countUnit)
                BehaviorBuild();

            cooldawnTimer = 0f;
        }
    }

    protected override void BehaviorBuild() 
    { 
        Instantiate(unitPrefab, spawnPoint.position, Quaternion.Euler(0, 180, 0));
        countUnit++;
    }
}
