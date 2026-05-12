using UnityEngine;

public class InteractBuildings : Building
{
    [field: SerializeField] public int ConstructionPrice { get; set; }
    [SerializeField] protected float cooldown;

    protected virtual void BehaviorBuild() { }

    protected override void BuildingDestroy(bool destroyPlayer = false)
    {
        if (destroyPlayer)
        {
            BalanceManager.Instance.AddBalance(ConstructionPrice / 2);
        }

        base.BuildingDestroy();
    }

    public void CallDestroy()
    {
        BuildingDestroy(true);
    }
}
