public static class MageTowerManager
{
    public static bool IsBuilt { get; private set; }

    public static void OnBuilt()
    {
        IsBuilt = true;
    }

    public static void OnDestroyed()
    {
        IsBuilt = false;
    }
}
