using UnityEngine;

public class Kingdom : Building
{
    protected override void BuildingDestroy(bool destroyPlayer = false)
    {
        base.BuildingDestroy();

        GameOver.Instance.GameOverFunc();
    }
}
