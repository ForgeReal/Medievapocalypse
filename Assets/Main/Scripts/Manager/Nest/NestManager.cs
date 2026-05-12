using System.Collections.Generic;
using UnityEngine;

public class NestManager : MonoBehaviour
{
    public static NestManager Instance { get; private set; }

    [field: SerializeField] public List<ZombieNestSpawner> NestInScene { get; private set; }

    // Вызываеться при изменении количества гнезд
    public System.Action<int> OnNestCountChanged;

    public int NestCount => NestInScene?.Count ?? 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        NestInScene = new List<ZombieNestSpawner>();
    }

    public void AddNest(ZombieNestSpawner nest)
    {
        if (!NestInScene.Contains(nest))
        {
            NestInScene.Add(nest);
            OnNestCountChanged?.Invoke(NestCount);
        }
    }

    public void RemoveNest(ZombieNestSpawner nest)
    {
        if (NestInScene.Contains(nest))
        {
            NestInScene.Remove(nest);
            OnNestCountChanged?.Invoke(NestCount);
        }
    }
}