public class MageTowerBuilding : InteractBuildings
{
    protected override void Start()
    {
        base.Start();

        if (MageTowerManager.IsBuilt)
        {
            Destroy(gameObject);
            return;
        }

        MageTowerManager.OnBuilt();
    }

    protected override void BuildingDestroy(bool destroyPlayer = false)
    {
        MageTowerManager.OnDestroyed();

        base.BuildingDestroy(destroyPlayer);
    }
}