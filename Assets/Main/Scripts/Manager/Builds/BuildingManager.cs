using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance { get; private set; }

    [field: SerializeField] public List<Building> BuildingInScene { get; private set; }
    [field: SerializeField] public int MaxBuildingCount { get; set; }

    public System.Action<int> OnBuildingCountChanged;

    public int BuildingCount => BuildingInScene?.Count ?? 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        BuildingInScene = new List<Building>();
    }

    public void AddBuild(Building build)
    {
        if (!BuildingInScene.Contains(build))
        {
            BuildingInScene.Add(build);
            OnBuildingCountChanged?.Invoke(BuildingCount);
        }
    }

    public void RemoveBuild(Building build)
    {
        if (BuildingInScene.Contains(build))
        {
            BuildingInScene.Remove(build);
            OnBuildingCountChanged?.Invoke(BuildingCount);
        }
    }

    public bool CheckBuildingCountIsMax()
    {
        if (BuildingInScene.Count >= MaxBuildingCount)
            return true;
        else
            return false;
    }
}
